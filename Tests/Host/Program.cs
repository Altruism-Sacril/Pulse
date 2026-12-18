using System;
using System.IO;
using System.Diagnostics;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Platform;
using osu.Framework.Threading;
using osu.Game.Beatmaps;
using osu.Game.Graphics;
using osu.Game.Overlays;
using osu.Game.Rulesets;
using osu.Game.Rulesets.Configuration;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.UserInterface;
using osu.Game.Overlays.Toolbar;

// Exercise the real user ruleset loader with an isolated storage root.
internal sealed class Addons(string path) : RulesetStore(new NativeStorage(path))
{
    public override IEnumerable<RulesetInfo> AvailableRulesets => Array.Empty<RulesetInfo>();
    public Ruleset OpenPulse()
    {
        Type t = LoadedAssemblies.Values.Single(x => UserRulesetAssemblies.Contains(x.Assembly)
            && x.Assembly.GetName().Name == "osu.Game.Rulesets.Pulse");
        return (Ruleset)Activator.CreateInstance(t);
    }
}

// No osu! client, account, graphics, playback or game data is used.
internal sealed partial class Probe : osu.Framework.Game, IRulesetConfigCache
{
    private readonly Stopwatch timer = new();
    private readonly int fps;
    private readonly int audio;
    private bool finished;
    private int frames;
    private bool measuring;
    private int phase;
    private double initialAudio, initialDraw, initialUpdate, initialInput;
    private ToolbarRulesetTabButton pulse;
    private TabControl<RulesetInfo>.TabFillFlowContainer row;
    private ReferenceTab left, right;
    private sealed partial class ReferenceTab : TabItem<RulesetInfo>
    {
        public ReferenceTab() : base(new RulesetInfo())
        {
            Width = 48;
            RelativeSizeAxes = Axes.Y;
        }
        protected override void OnActivated() { }
        protected override void OnDeactivated() { }
    }

    public Probe(int fps, int audio) { this.fps = fps; this.audio = audio; }
    public IRulesetConfigManager GetConfigFor(Ruleset ruleset) => null;

    protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
    {
        var d = new DependencyContainer(base.CreateChildDependencies(parent));
        d.CacheAs<IRulesetConfigCache>(this);
        d.Cache(new OsuColour());
        d.Cache(new osu.Game.Configuration.SessionStatics());
        d.Cache(new OverlayColourProvider(230));
        return d;
    }

    protected override void LoadComplete()
    {
        base.LoadComplete();
        using var addons = new Addons(Path.Combine(AppContext.BaseDirectory, "sample"));
        var rule = addons.OpenPulse();
        Console.WriteLine("User ruleset loaded by osu!lazer: " + rule.Description);
        if (rule.RulesetInfo.OnlineID != -1) throw new Exception("Unexpected online ID");
        if (rule.RulesetAPIVersionSupported != Ruleset.CURRENT_RULESET_API_VERSION) throw new Exception("API version mismatch");
        rule.CreateAllMods();
        using var icon = rule.CreateIcon();
        rule.CreateResourceStore();
        var converter=rule.CreateBeatmapConverter(new Beatmap());
        if (converter.CanConvert()) throw new Exception("Unexpected gameplay conversion");
        rule.CreateBeatmapProcessor(converter.Convert());
        var config = Host.Dependencies.Get<FrameworkConfigManager>();
        config.SetValue(FrameworkSetting.ExecutionMode, ExecutionMode.MultiThreaded);
        config.SetValue(FrameworkSetting.FrameSync, FrameSync.Unlimited);
        initialUpdate = Host.MaximumUpdateHz;
        initialDraw = Host.MaximumDrawHz;
        initialAudio = Host.AudioThread.ActiveHz;
        initialInput = Host.InputThread.ActiveHz;
        if (rule.CreateSettings() != null) throw new Exception("Unexpected settings section");
        row = new TabControl<RulesetInfo>.TabFillFlowContainer
        {
            Direction = FillDirection.Horizontal,
            Height = 48,
            AutoSizeAxes = Axes.X
        };
        row.Add(left = new ReferenceTab());
        row.Add(pulse = new ToolbarRulesetTabButton(rule.RulesetInfo));
        row.Add(right = new ReferenceTab());
        Add(row);
        timer.Start();
    }

    protected override void Update()
    {
        base.Update();
        if (finished || !timer.IsRunning) return;
        if (phase != 0)
        {
            if (timer.ElapsedMilliseconds < 300) return;
            if (phase == 1)
            {
                if (Host.AudioThread.ActiveHz != initialAudio || Host.MaximumDrawHz != initialDraw
                    || Host.InputThread.ActiveHz != initialInput || Host.MaximumUpdateHz != initialUpdate)
                    throw new Exception("The old limits were not restored.");
                phase = 2;
                Host.Dependencies.Get<FrameworkConfigManager>().SetValue(FrameworkSetting.FrameSync, FrameSync.Unlimited);
                timer.Restart();
                return;
            }
            checkProfile();
            Console.WriteLine("Restored native limits and re-enabled Pulse.");
            finished = true;
            Host.Exit();
            return;
        }
        if (!measuring && timer.ElapsedMilliseconds > 700) { measuring = true; timer.Restart(); frames = 0; }
        if (!measuring) return;
        frames++;
        if (timer.ElapsedMilliseconds < 1800) return;
        Console.WriteLine("headless updates/s = {0:F0}, targets update/input/draw/audio = {1}/{2}/{3}/{4}",
            frames / timer.Elapsed.TotalSeconds, Host.UpdateThread.ActiveHz, Host.InputThread.ActiveHz, Host.DrawThread.ActiveHz, Host.AudioThread.ActiveHz);
        checkProfile();
        phase = 1;
        Host.Dependencies.Get<FrameworkConfigManager>().SetValue(FrameworkSetting.FrameSync, FrameSync.Limit2x);
        timer.Restart();
    }

    private void checkProfile()
    {
        Console.WriteLine("Settings section absent, toolbar width = {0}, Pulse width = {1}, neighbour at x = {2}", row.DrawWidth, pulse.DrawWidth, right.DrawPosition.X);
        if (!pulse.IsLoaded || pulse.DrawWidth != 0 || pulse.Enabled.Value || pulse.Child.IsPresent)
            throw new Exception("Unexpected Pulse toolbar content or interactive area.");
        if (Math.Abs(row.DrawWidth-96)>0.01 || Math.Abs(right.DrawPosition.X-48)>0.01 || left.DrawWidth!=48)
            throw new Exception("Unexpected gap or change to a neighbouring toolbar item.");
        double expected = fps == 0 ? double.MaxValue : fps;
        if (Host.MaximumUpdateHz != expected || Host.MaximumDrawHz != expected || Host.InputThread.ActiveHz != expected
            || Host.AudioThread.ActiveHz != audio || Host.UpdateThread.ActiveHz != expected || Host.DrawThread.ActiveHz != expected)
            throw new Exception("Profile did not reach all four game threads.");
    }

    [STAThread]
    public static int Main(string[] args)
    {
        int fps = args.Length > 0 ? int.Parse(args[0]) : 2000;
        int audio = args.Length > 1 ? int.Parse(args[1]) : 1000;
        if (args.Length>2)
        {
            var culture=System.Globalization.CultureInfo.GetCultureInfo(args[2]);
            System.Globalization.CultureInfo.CurrentUICulture=culture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture=culture;
        }
        Environment.CurrentDirectory = AppContext.BaseDirectory;
        string profile = Path.Combine(AppContext.BaseDirectory,"sample","rulesets","PulseLauncher.rates");
        if (File.Exists(Path.Combine(AppContext.BaseDirectory,"osu!.exe"))) throw new Exception("Run from the test build directory.");
        using var file = new FileStream(profile, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
        using (var writer = new StreamWriter(file,System.Text.Encoding.ASCII,1024,true))
            writer.Write($"Pulse/1 {fps} {audio}");
        file.Close();
        try
        {
            using var host = new HeadlessGameHost("pulse-test-"+Guid.NewGuid().ToString("N"));
            using var game = new Probe(fps, audio);
            host.Run(game);
            return game.finished ? 0 : 1;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        finally { File.Delete(profile); }
    }
}

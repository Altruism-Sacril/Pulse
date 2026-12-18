using System.IO;
using global::Pulse;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Framework.Threading;
using osu.Game.Overlays.Toolbar;

namespace osu.Game.Rulesets.Pulse;

// The public ruleset API creates a toolbar button even for non-playable tools.
// Adapt only the tab that owns this icon. Keep its entry in the tab map because
// the game still calls SelectItem by index on Ctrl+number.
internal sealed partial class PulseToolbarIcon : SpriteIcon
{
    [Resolved]
    private GameHost Host { get; set; }
    private Bindable<FrameSync> sync;
    private Bindable<ExecutionMode> mode;
    private Rates rates;
    private double oldInput, oldAudio, oldUpdate, oldDraw;
    private bool engaged;
    private bool attached;

    internal PulseToolbarIcon() { Icon = FontAwesome.Solid.Heartbeat; }

    protected override void LoadComplete()
    {
        base.LoadComplete();

        // Other consumers of CreateIcon (e.g. inspection and compatibility
        // checks) should get the normal icon and have no side effects.
        Drawable node = Parent;
        while (node != null && node is not ToolbarRulesetTabButton)
            node = node.Parent;
        if (node is not ToolbarRulesetTabButton tab || tab.Value.ShortName != PulseRuleset.Id)
            return;

        // Hide the content as well as removing the width. TabControl may call
        // Show() on a row-zero tab during layout, so tab.Hide() alone is insufficient.
        tab.Enabled.Value = false;
        tab.Child.Alpha = 0;
        tab.AutoSizeAxes &= ~Axes.X;
        tab.Width = 0;
        tab.Masking = true;

        string folder = Path.GetDirectoryName(typeof(PulseToolbarIcon).Assembly.Location);
        rates = Rates.Read(folder);
        if (rates == null)
        {
            Logger.Log("Pulse Launcher 1.1.0: missing or invalid rate profile. The game's limits are unchanged.");
            return;
        }

        var framework = Host.Dependencies.Get<FrameworkConfigManager>();
        sync = framework.GetBindable<FrameSync>(FrameworkSetting.FrameSync);
        mode = framework.GetBindable<ExecutionMode>(FrameworkSetting.ExecutionMode);
        attached = true;
        sync.ValueChanged += syncChanged;
        mode.ValueChanged += modeChanged;
        if (Host.Window != null)
            Host.Window.CurrentDisplayMode.ValueChanged += displayChanged;
        refresh();
    }

    private void displayChanged(ValueChangedEvent<DisplayMode> change) => refresh();
    private void syncChanged(ValueChangedEvent<FrameSync> change) => refresh();
    private void modeChanged(ValueChangedEvent<ExecutionMode> change) => refresh();
    private void refresh()
    {
        // This is a layout-independent preference. An invisible drawable does not tick.
        if (attached && !IsDisposed) Host.UpdateThread.Scheduler.AddOnce(apply);
    }

    private void apply()
    {
        if (!attached || IsDisposed || rates == null) return;
        if (sync.Value != FrameSync.Unlimited || mode.Value != ExecutionMode.MultiThreaded)
        {
            if (engaged)
            {
                // Keep any new native frame limit already chosen by the game.
                double target = RateControl.Target(rates);
                if (Host.MaximumUpdateHz == target) Host.MaximumUpdateHz = oldUpdate;
                if (Host.MaximumDrawHz == target) Host.MaximumDrawHz = oldDraw;
                if (Host.AudioThread.ActiveHz == rates.Audio) Host.AudioThread.ActiveHz = oldAudio;
                if (Host.InputThread.ActiveHz == RateControl.Target(rates)) Host.InputThread.ActiveHz = oldInput;
                engaged = false;
            }
            Logger.Log("Pulse Launcher 1.1.0 paused. Select Unlimited and Multi-threaded to apply the selected rates.");
            return;
        }
        if (!engaged)
        {
            oldUpdate = Host.MaximumUpdateHz;
            oldDraw = Host.MaximumDrawHz;
            oldInput = Host.InputThread.ActiveHz;
            oldAudio = Host.AudioThread.ActiveHz;
        }
        RateControl.Apply(Host, rates);
        engaged = true;
        string fps = rates.Fps == 0 ? "unlimited" : rates.Fps.ToString();
        Logger.Log($"Pulse Launcher 1.1.0 active. Update/Input/Draw = {fps}, Audio = {rates.Audio} Hz.");
    }

    protected override void Dispose(bool isDisposing)
    {
        if (isDisposing && attached)
        {
            attached = false;
            sync.ValueChanged -= syncChanged;
            mode.ValueChanged -= modeChanged;
            if (Host?.Window != null)
                Host.Window.CurrentDisplayMode.ValueChanged -= displayChanged;
        }
        base.Dispose(isDisposing);
    }
}

internal static class RateControl
{
    internal static double Target(Rates rates) => rates.Fps == 0 ? double.MaxValue : rates.Fps;

    // Apply just the four public timing controls. Leave inactive limits and audio devices alone.
    internal static void Apply(GameHost host, Rates rates)
    {
        host.MaximumUpdateHz = Target(rates);
        host.InputThread.ActiveHz = Target(rates);
        host.MaximumDrawHz = Target(rates);
        host.AudioThread.ActiveHz = rates.Audio;
    }
}

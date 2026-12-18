using System;
using System.Collections.Generic;
using System.IO;
using global::Pulse;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Configuration;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Framework.Threading;
using osu.Game.Overlays.Settings;

namespace osu.Game.Rulesets.Pulse;

// The client creates settings on demand. No startup hook, binary edits or access to account APIs.
internal sealed partial class PulseSection : RulesetSettingsSubsection
{
    [Resolved]
    private GameHost Host { get; set; }
    private readonly SettingsNote status = new();
    private Bindable<FrameSync> sync;
    private Bindable<ExecutionMode> mode;
    private Rates rates;
    private readonly string lang = Language.Read(Language.Home);
    private double oldInput, oldAudio, oldUpdate, oldDraw;
    private bool engaged;

    internal PulseSection(Ruleset ruleset) : base(ruleset) { Add(status); }
    public override IEnumerable<LocalisableString> FilterTerms => new LocalisableString[] { "Pulse", "FPS", "Audio" };

    protected override void LoadComplete()
    {
        base.LoadComplete();
        string folder = Path.GetDirectoryName(typeof(PulseSection).Assembly.Location);
        rates = Rates.Read(folder);
        if (rates == null)
        {
            report(Language.Pick(lang,"Pulse выключен. Выбери настройки в Pulse Launcher и перезапусти игру.", "Pulse is off. Choose your rates in Pulse Launcher and restart the game.", "Pulse 已关闭。请在 Pulse Launcher 中选择频率后重启游戏。"), true);
            return;
        }

        var framework = Host.Dependencies.Get<FrameworkConfigManager>();
        sync = framework.GetBindable<FrameSync>(FrameworkSetting.FrameSync);
        mode = framework.GetBindable<ExecutionMode>(FrameworkSetting.ExecutionMode);
        sync.BindValueChanged(_ => refresh());
        mode.BindValueChanged(_ => refresh());
        if (Host.Window != null)
            Host.Window.CurrentDisplayMode.BindValueChanged(displayChanged);
        refresh();
    }

    private void displayChanged(ValueChangedEvent<DisplayMode> change) => refresh();
    private void refresh() => Scheduler.AddOnce(apply);

    private void report(string text, bool warning) =>
        status.Current.Value = new SettingsNote.Data(text, warning ? SettingsNote.Type.Warning : SettingsNote.Type.Informational);

    private void apply()
    {
        if (IsDisposed || rates == null) return;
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
            report(Language.Pick(lang,"Pulse на паузе. Выбери Unlimited в ограничителе кадров и многопоточный режим.", "Pulse is paused. Select Unlimited and Multi-threaded in the graphics settings.", "Pulse 已暂停。请在图形设置中选择无限制（Unlimited）和多线程模式。"), true);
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
        string fps = rates.Fps == 0 ? Language.Pick(lang,"без лимита", "uncapped", "不限制") : rates.Fps + " FPS";
        report(string.Format(Language.Pick(lang,"Pulse включён. Цель для игры и ввода — {0}. Звук — {1} Гц. Играй в своём обычном режиме.", "Pulse is on. Game and input target — {0}. Audio — {1} Hz. Play your usual mode.", "Pulse 已启用。游戏和输入的目标频率为 {0}，音频处理频率为 {1} Hz。请使用平时的游戏模式。"),fps,rates.Audio), false);
    }

    protected override void Dispose(bool isDisposing)
    {
        if (isDisposing && Host?.Window != null)
            Host.Window.CurrentDisplayMode.ValueChanged -= displayChanged;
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

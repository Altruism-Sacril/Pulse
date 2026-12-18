// Settings-only ruleset. Based in part on the MIT-licensed Custom FPS ruleset
// by The Fantastic Loki. See THIRD-PARTY-NOTICES.md.
using System;
using System.Collections.Generic;
using System.Threading;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Difficulty.Preprocessing;
using osu.Game.Rulesets.Difficulty.Skills;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Pulse;

// No legacy ID, playable conversions, key bindings, score logic or gameplay mods.
public sealed class PulseRuleset : Ruleset
{
    public override string Description => "Pulse Launcher";
    public override string ShortName => "pulsefps";
    public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Heartbeat };
    public override RulesetSettingsSubsection CreateSettings() => new PulseSection(this);
    public override IEnumerable<Mod> GetModsFor(ModType type) => Array.Empty<Mod>();
    public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => Array.Empty<KeyBinding>();
    public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new EmptyConverter(beatmap);
    public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) => new EmptyDifficulty(RulesetInfo, beatmap);
    public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod> mods = null) =>
        new EmptyDrawable(this, beatmap, mods);

    private sealed class EmptyConverter(IBeatmap source) : IBeatmapConverter
    {
        public event Action<HitObject, IEnumerable<HitObject>> ObjectConverted { add { } remove { } }
        public IBeatmap Beatmap => source;
        public bool CanConvert() => false;
        // The game does an empty-map compatibility check even for non-playable rulesets.
        public IBeatmap Convert(CancellationToken cancellationToken = default) => new Beatmap();
    }

    private sealed class EmptyDifficulty(IRulesetInfo info, IWorkingBeatmap map) : DifficultyCalculator(info, map)
    {
        protected override DifficultyAttributes CreateDifficultyAttributes(IBeatmap map, Mod[] mods, Skill[] skills) => new(mods, 0);
        protected override IEnumerable<DifficultyHitObject> CreateDifficultyHitObjects(IBeatmap map, Mod[] mods) => Array.Empty<DifficultyHitObject>();
        protected override Skill[] CreateSkills(IBeatmap map, Mod[] mods) => Array.Empty<Skill>();
    }

    private enum NoBinding { None }
    private sealed partial class EmptyField : Playfield { }
    private sealed partial class EmptyInput(RulesetInfo info) : RulesetInputManager<NoBinding>(info, 0, SimultaneousBindingMode.Unique);
    private sealed partial class EmptyDrawable(PulseRuleset rules, IBeatmap map, IReadOnlyList<Mod> mods)
        : DrawableRuleset<HitObject>(rules, map, mods)
    {
        protected override Playfield CreatePlayfield() => new EmptyField();
        protected override PassThroughInputManager CreateInputManager() => new EmptyInput(Ruleset.RulesetInfo);
        public override DrawableHitObject<HitObject> CreateDrawableRepresentation(HitObject h) => null;
    }
}

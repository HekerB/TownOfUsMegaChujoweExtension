using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using TownOfUs.Modules.Localization;

namespace TouMegaChujoweExtension.Options.Roles.Crewmate;

public sealed class ForestallerOptions : AbstractOptionGroup<ForestallerRole>
{
    public override string GroupName => MiraLocaleManager.Get("ExtensionRoleForestaller", "Forestaller");

    [ModdedEnumOption<ForestallerRevealTiming>("ExtensionOptionForestallerRevealTiming", allowedValues: null, values: ["ExtensionOptionForestallerRevealTimingEnumNextMeeting", "ExtensionOptionForestallerRevealTimingEnumInstant"])]
    public ForestallerRevealTiming RevealTiming { get; set; } = ForestallerRevealTiming.Instant;

    [ModdedNumberOption("ExtensionOptionForestallerExtraShortTasks", 0f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float ExtraShortTasks { get; set; } = 1f;

    [ModdedNumberOption("ExtensionOptionForestallerExtraLongTasks", 0f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float ExtraLongTasks { get; set; } = 1f;
}

public enum ForestallerRevealTiming
{
    NextMeeting,
    Instant
}















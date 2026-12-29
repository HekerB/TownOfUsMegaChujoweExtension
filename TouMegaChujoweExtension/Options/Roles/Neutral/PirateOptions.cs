using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using TownOfUs.Modules.Localization;

namespace TouMegaChujoweExtension.Options.Roles.Neutral;

public sealed class PirateOptions : AbstractOptionGroup<PirateRole>
{
    public override string GroupName => MiraLocaleManager.Get("ExtensionRolePirate", "Pirate");

    [ModdedNumberOption("ExtensionOptionPirateDuelCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DuelCooldown { get; set; } = 25f;

    [ModdedToggleOption("ExtensionOptionPirateDrawCountsAsWin")]
    public bool DrawCountsAsWin { get; set; } = true;

    [ModdedToggleOption("ExtensionOptionPirateCantDuelSamePersonTwice")]
    public bool CantDuelSamePersonTwiceInARow { get; set; } = false;

    public ModdedNumberOption DuelsToWin { get; } =
        new("ExtensionOptionPirateDuelsToWin", 3f, 1f, 5f, 1f, MiraNumberSuffixes.None, "0");

    [ModdedEnumOption<PirateWinMode>("ExtensionOptionPirateWinMode", allowedValues: null, values: ["ExtensionOptionPirateWinModePirateWins",
         "ExtensionOptionPirateWinModePirateWinsWithOthers"])]
    public PirateWinMode WinMode { get; set; } = PirateWinMode.PirateWins;
}

public enum PirateWinMode
{
    PirateWins,
    PirateWinsWithOthers
}
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using TownOfUs.Modules.Localization;
using TownOfUs.Options.Roles.Neutral;

namespace TouMegaChujoweExtension.Options.Roles.Neutral;

public sealed class LawyerOptions : AbstractOptionGroup<LawyerRole>
{
    public override string GroupName => MiraLocaleManager.Get("ExtensionRoleLawyer", "Lawyer");

    [ModdedNumberOption("ExtensionOptionLawyerMaxObjections", 0f, 10f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxObjections { get; set; } = 1f;

    [ModdedNumberOption("ExtensionOptionLawyerMaxObjectionsPerMeeting", 0f, 10f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxObjectionsPerMeeting { get; set; } = 1f;

    [ModdedToggleOption("ExtensionOptionLawyerDieOnClientDeath")]
    public bool DieOnClientDeath { get; set; }

    [ModdedToggleOption("ExtensionOptionLawyerGetVotedOutWithClient")]
    public bool GetVotedOutWithClient { get; set; } = true;

    [ModdedToggleOption("ExtensionOptionLawyerCanSeeClientRole")]
    public bool CanSeeClientRole { get; set; } = true;

    [ModdedToggleOption("ExtensionOptionLawyerObjectionPreventsSameVote")]
    public bool ObjectionPreventsSameVote { get; set; } = true;

    [ModdedNumberOption("ExtensionOptionLawyerKillerClientChance", 0f, 100f, 10f, MiraNumberSuffixes.Percent)]
    public float KillerClientChance { get; set; } = 50f;

    public ModdedEnumOption<BecomeOptions> OnClientDeath { get; } =
    new("ExtensionOptionLawyerBecomesClientDeath", BecomeOptions.Crew,
        allowedValues: null, values: ["CrewmateKeyword", "TouRoleAmnesiac", "TouRoleSurvivor", "TouRoleMercenary", "TouRoleJester"])
    {
        Visible = () => !OptionGroupSingleton<LawyerOptions>.Instance.DieOnClientDeath,
    };

    [ModdedEnumOption<LawyerWinMode>("ExtensionOptionLawyerWinMode", allowedValues: null, values: ["ExtensionOptionLawyerWinModeEnumWithClient", "ExtensionOptionLawyerWinModeEnumStealWin"])]
    public LawyerWinMode WinMode { get; set; } = LawyerWinMode.WinWithClient;
}

public enum LawyerWinMode
{
    WinWithClient,
    StealWin
}
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using TownOfUs.Modules.Localization;
using TownOfUs;
using UnityEngine;

namespace TouMegaChujoweExtension.Options.Roles.Crewmate;

public sealed class MayorExtensionOptions : AbstractOptionGroup
{
    public override string GroupName => MiraLocaleManager.Get("TOUMCEBetterRolePrefix") + MiraLocaleManager.Get("Mayor");
    public override Color GroupColor => TownOfUsColors.Mayor;
    public override MenuCategory ParentMenu => MenuCategory.CustomOne;
    public override uint GroupPriority => 104;

    [ModdedNumberOption("ExtensionOptionMayorVoteCount", 3, 10, 1, MiraNumberSuffixes.None)]
    public float VoteCount { get; set; } = 3f;
}












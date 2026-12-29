using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using TownOfUs.Modules.Localization;
using MiraAPI.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Options.Modifiers.Universal;

public sealed class DrunkModifierOptions : AbstractOptionGroup<DrunkModifier>
{
    public override string GroupName => MiraLocaleManager.Get("ExtensionModifierDrunk");
    public override Color GroupColor => new Color32(64, 168, 100, 255);
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.IsClassicRoleAssignment;
    public override uint GroupPriority => 52;

    public ModdedNumberOption DrunkDuration { get; } =
        new("ExtensionModifierDrunkDuration", 3f, 1f, 20f, 1f, MiraNumberSuffixes.None);
}














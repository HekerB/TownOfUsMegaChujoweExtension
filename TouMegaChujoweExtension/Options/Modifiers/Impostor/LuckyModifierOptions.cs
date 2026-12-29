using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Options.Modifiers.Impostor;

public sealed class LuckyModifierOptions : AbstractOptionGroup<LuckyModifier>
{
    public override string GroupName => "Lucky";
    public override Color GroupColor => new Color32(214, 64, 66, 255);
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.IsClassicRoleAssignment;
    public override uint GroupPriority => 30;

    public ModdedNumberOption LuckyMinCooldown { get; } =
        new("ExtensionModifierLuckyMinCooldown", 10f, 0f, 60f, 1f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption LuckyMaxCooldown { get; } =
        new("ExtensionModifierLuckyMaxCooldown", 50f, 0f, 60f, 1f, MiraNumberSuffixes.Seconds);
}














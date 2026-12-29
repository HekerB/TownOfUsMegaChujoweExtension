using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Modifiers.Impostor;

public sealed class LuckyModifier : TouGameModifier, IWikiDiscoverable
{
    public override string IdPrefix => "TouMegaChujoweExtension.Modifier";
    public override string IdPart => "Lucky";
    public override string ModifierName => MiraLocaleManager.Get($"ExtensionModifier{IdPart}");
    public override string IntroInfo => ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}IntroBlurb");
    public override LoadableAsset<Sprite>? ModifierIcon => TouExtensionModifierIcons.LuckyModifierIcon;
    public override Color FreeplayFileColor => new Color32(255, 200, 0, 255);
    public override ModifierFaction FactionType => ModifierFaction.ImpostorPassive;

    public List<CustomButtonWikiDescription> Abilities { get; } = [];

    public override string GetDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}TabDescription");
    }

    public string GetAdvancedDescription()
    {
        var description = ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}WikiDescription");
        description += MiscUtils.AppendOptionsText(GetType());
        return description;
    }

    public override int GetAssignmentChance()
    {
        return (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.LuckyChance;
    }

    public override int GetAmountPerGame()
    {
        return (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.LuckyAmount;
    }

    public override bool IsModifierValidOn(RoleBehaviour role)
    {
        if (!base.IsModifierValidOn(role))
            return false;

        if (!role.IsImpostor())
            return false;

        var roleName = role.GetType().Name;
        return roleName is not ("WarlockRole" or "OutlawRole" or "ScavengerRole");
    }

    public static float GetRandomKillCooldown()
    {
        var opts = OptionGroupSingleton<LuckyModifierOptions>.Instance;
        var min = opts.LuckyMinCooldown;
        var max = opts.LuckyMaxCooldown;

        if (min > max)
            (min, max) = (max, min);

        return UnityEngine.Random.Range(min, max);
    }
}















using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modifiers;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Modifiers.Crewmate;

public sealed class PublicityModifier : TouGameModifier, IWikiDiscoverable, IColoredModifier, IGuessable
{
    public override string IdPrefix => "TouMegaChujoweExtension.Modifier";
    public override string IdPart => "Publicity";
    public override string ModifierName => MiraLocaleManager.Get($"ExtensionModifier{IdPart}");
    public override string IntroInfo => ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}IntroBlurb");
    public override LoadableAsset<Sprite>? ModifierIcon => TouExtensionModifierIcons.PublicityVoteModifierIcon;

    public override ModifierFaction FactionType => ModifierFaction.CrewmatePassive;
    public override Color FreeplayFileColor => new Color32(140, 255, 255, 255);
    public Color ModifierColor => TouExtensionColors.Publicity;
    public string GuesserName => ModifierName;
    public static Color GuesserColor => TouExtensionColors.Publicity;
    public static Sprite? GuesserIcon => TouExtensionModifierIcons.PublicityVoteModifierIcon.LoadAsset();
    public bool CanBeGuessed => GetAmountPerGame() > 0;

    public override string GetDescription()
        => ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}TabDescription");

    public string GetAdvancedDescription()
        => ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}WikiDescription");

    public List<CustomButtonWikiDescription> Abilities { get; } = [];

    public override int GetAssignmentChance()
        => (int)OptionGroupSingleton<CrewmateModifierOptions>.Instance.PublicityChance.Value;

    public override int GetAmountPerGame()
        => (int)OptionGroupSingleton<CrewmateModifierOptions>.Instance.PublicityAmount;

    public override bool IsModifierValidOn(RoleBehaviour role)
    {
        if (!base.IsModifierValidOn(role)) return false;
        if (!role.IsCrewmate()) return false;
        if (role is ProsecutorRole) return false;
        return true;
    }
}















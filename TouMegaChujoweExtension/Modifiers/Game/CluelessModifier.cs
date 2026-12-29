using MiraAPI.GameOptions;
using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Modifiers.Game;

public sealed class CluelessModifier : UniversalGameModifier, IWikiDiscoverable
{
    public override string IdPrefix => "TouMegaChujoweExtension.Modifier";
    public override string IdPart => "Clueless";
    public override string ModifierName => MiraLocaleManager.Get($"ExtensionModifier{IdPart}");
    public override string IntroInfo => ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}IntroBlurb");
    public override LoadableAsset<Sprite> ModifierIcon => TouExtensionModifierIcons.CluelessModifierIcon;

    public override string GetDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}TabDescription");
    }

    public string GetAdvancedDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionModifier{IdPart}WikiDescription")
               + MiscUtils.AppendOptionsText(GetType());
    }

    public override Color FreeplayFileColor => new Color32(180, 180, 180, 255);
    public override ModifierFaction FactionType => ModifierFaction.UniversalPassive;
    public List<CustomButtonWikiDescription> Abilities { get; } = [];

    public override int GetAssignmentChance()
    {
        return (int)OptionGroupSingleton<UniversalModifierOptions>.Instance.CluelessChance;
    }

    public override int GetAmountPerGame()
    {
        return (int)OptionGroupSingleton<UniversalModifierOptions>.Instance.CluelessAmount;
    }

    public override bool IsModifierValidOn(RoleBehaviour role)
    {
        if (!base.IsModifierValidOn(role) || role is SnitchRole || role is ForestallerRole)
        {
            return false;
        }

        var player = role.Player;
        if (player == null || player.Data == null)
        {
            return false;
        }

        if (player.Data.IsDead)
        {
            return false;
        }

        if (role is HaunterRole || role is SpectreRole)
        {
            return false;
        }

        return true;
    }

    public override void OnActivate()
    {
        base.OnActivate();

        if (!Player.AmOwner)
        {
            return;
        }

        try
        {
            if (HudManager.Instance != null && HudManager.Instance.TaskPanel != null &&
                HudManager.Instance.TaskPanel.taskText != null)
            {
                HudManager.Instance.TaskPanel.taskText.text = string.Empty;
            }

            if (MapBehaviour.Instance != null)
            {
                MapBehaviour.Instance.taskOverlay?.Hide();
            }
        }
        catch
        {
        }
    }
}
















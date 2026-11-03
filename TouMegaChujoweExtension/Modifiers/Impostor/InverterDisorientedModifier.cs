using MiraAPI.Modifiers;
using MiraAPI.Modifiers.Types;
using MiraAPI.Utilities.Assets;
using TouMegaChujoweExtension.Modules;
using TownOfUs.Modifiers.Impostor.Herbalist;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace TouMegaChujoweExtension.Modifiers.Impostor;

public sealed class InverterDisorientedModifier(float duration) : TimedModifier
{
    public override string ModifierName => TouLocale.Get("ExtensionModifierDisoriented", "Disoriented");
    public override bool HideOnUi => true;
    public override LoadableAsset<Sprite>? ModifierIcon => null;
    public override float Duration => duration;
    public override bool AutoStart => true;

    public override void OnActivate()
    {
        if (Player != null && Player.AmOwner)
        {
            InverterCameraBehaviour.Apply();
        }
    }

    public override void OnDeactivate()
    {
        if (Player != null && Player.AmOwner)
        {
            InverterCameraBehaviour.ResetCamera();
        }
    }

    public override void OnDeath(DeathReason reason)
    {
        if (Player != null && Player.AmOwner)
        {
            InverterCameraBehaviour.ResetCameraImmediate();
        }

        CleanupSubModifiers();
        ModifierComponent?.RemoveModifier(this);
    }

    public override void OnMeetingStart()
    {
        if (Player != null && Player.AmOwner)
        {
            InverterCameraBehaviour.ResetCameraImmediate();
        }

        CleanupSubModifiers();
        ModifierComponent?.RemoveModifier(this);
    }

    private void CleanupSubModifiers()
    {
        if (Player == null)
        {
            return;
        }

        foreach (var mod in Player.GetModifiers<InjectedInvertedControlsModifier>()
                     .Where(m => m.InjectionId == Guid.Empty)
                     .ToList())
        {
            ModifierComponent?.RemoveModifier(mod);
        }

        foreach (var mod in Player.GetModifiers<HerbalistConfusedModifier>().ToList())
        {
            ModifierComponent?.RemoveModifier(mod);
        }
    }
}

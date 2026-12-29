using HarmonyLib;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using TownOfUs.Utilities;

namespace TouMegaChujoweExtension.Patches.Roles.Spiteful;

[HarmonyPatch(typeof(CustomActionButton), nameof(CustomActionButton.Timer), MethodType.Setter)]
public static class SpitefulCooldownPatch
{
    public static void Prefix(CustomActionButton __instance, ref float value)
    {
        // A countdown writes a smaller value every frame. Only scale a new cooldown.
        if (value <= 0f || value <= __instance.Timer || __instance.EffectActive)
        {
            return;
        }

        var player = PlayerControl.LocalPlayer;
        if (player == null || player.Data == null || !player.AmOwner || player.HasDied())
        {
            return;
        }

        var effect = player.GetModifier<SpitefulEffectModifier>();
        if (effect?.EffectType == SpitefulEffectType.IncreasedCooldowns)
        {
            value *= effect.CooldownMultiplier;
        }
    }
}

using HarmonyLib;
using MiraAPI.Modifiers;
using TownOfUs.Buttons;
using TouMegaChujoweExtension.Modifiers.Crewmate;

namespace TouMegaChujoweExtension.Patches.Roles.Injector;

[HarmonyPatch(typeof(TownOfUsButton))]
public static class InjectorRegenerationPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(TownOfUsButton.FixedUpdateHandler))]
    public static void FixedUpdateHandlerPostfix(TownOfUsButton __instance, PlayerControl playerControl)
    {
        if (playerControl == null || !playerControl.AmOwner)
        {
            return;
        }

        if (playerControl.HasModifier<InjectedRegenerationModifier>())
        {
            if (__instance.Timer > 0 && !__instance.TimerPaused)
            {
                __instance.Timer -= UnityEngine.Time.deltaTime * 0.5f;
            }
        }
        else if (playerControl.HasModifier<DoctorRegenerationModifier>() && __instance.Timer > 0 && !__instance.TimerPaused)
        {
            __instance.Timer -= UnityEngine.Time.deltaTime * 1.0f;
        }
    }
}
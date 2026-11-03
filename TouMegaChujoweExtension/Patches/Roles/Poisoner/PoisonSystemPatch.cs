using HarmonyLib;
using TouMegaChujoweExtension.Modules;
using TownOfUs.Utilities;

namespace TouMegaChujoweExtension.Patches.Roles.Poisoner;

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class PoisonSystemUpdatePatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        PoisonSystem.Update();
    }
}

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
public static class PoisonMeetingStartPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        PoisonSystem.RoundReset();
    }
}

[HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
public static class PoisonExileWrapUpPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        PoisonSystem.RoundReset();
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
public static class PoisonGameEndPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        PoisonSystem.FullReset();
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CanMove), MethodType.Getter)]
public static class PoisonerStasisCanMovePatch
{
    [HarmonyPrefix]
    public static bool Prefix(PlayerControl __instance, ref bool __result)
    {
        if (PoisonSystem.IsPlayerInStasis(__instance.PlayerId))
        {
            __result = false;
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
public static class PoisonerStasisFixedUpdatePatch
{
    public static System.Collections.Generic.HashSet<byte> FrozenPlayers { get; } = new();

    [HarmonyPostfix]
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null) return;

        bool inStasis = PoisonSystem.IsPlayerInStasis(__instance.PlayerId);
        if (inStasis && !__instance.HasDied())
        {
            if (__instance.moveable)
            {
                __instance.moveable = false;
                FrozenPlayers.Add(__instance.PlayerId);
            }
            if (__instance.MyPhysics != null && __instance.MyPhysics.body != null)
            {
                __instance.MyPhysics.body.velocity = UnityEngine.Vector2.zero;
            }
        }
        else if (FrozenPlayers.Contains(__instance.PlayerId))
        {
            __instance.moveable = true;
            FrozenPlayers.Remove(__instance.PlayerId);
        }
    }
}

[HarmonyPatch(typeof(CustomNetworkTransform), nameof(CustomNetworkTransform.FixedUpdate))]
public static class PoisonerStasisNetworkTransformPatch
{
    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    public static bool Prefix(CustomNetworkTransform __instance)
    {
        if (__instance.myPlayer != null && PoisonSystem.IsPlayerInStasis(__instance.myPlayer.PlayerId))
        {
            return false;
        }
        return true;
    }
}















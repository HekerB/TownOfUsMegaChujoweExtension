using HarmonyLib;
using MiraAPI.Hud;
using TownOfUs.Utilities;

namespace TouMegaChujoweExtension.Patches.Roles.Pelican;

[HarmonyPatch]
public static class PelicanTargetBlockPatches
{
    [HarmonyPatch(typeof(TownOfUs.Utilities.Extensions), nameof(TownOfUs.Utilities.Extensions.GetClosestLivingPlayer))]
    [HarmonyPrefix]
    public static void GetClosestLivingPlayerPrefix(ref System.Predicate<PlayerControl>? predicate)
    {
        var originalPredicate = predicate;
        predicate = new System.Predicate<PlayerControl>(x =>
        {
            if (x == null || PelicanSystem.IsSwallowed(x.PlayerId)) return false;
            return originalPredicate == null || originalPredicate(x);
        });
    }

    [HarmonyPatch(typeof(CustomActionButton<PlayerControl>), nameof(CustomActionButton<PlayerControl>.IsTargetValid))]
    [HarmonyPostfix]
    public static void IsTargetValidPostfix(PlayerControl? target, ref bool __result)
    {
        if (target != null && PelicanSystem.IsSwallowed(target.PlayerId))
        {
            __result = false;
        }
    }
}

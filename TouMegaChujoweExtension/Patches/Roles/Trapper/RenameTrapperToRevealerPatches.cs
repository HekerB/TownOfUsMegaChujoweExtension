using HarmonyLib;
using TownOfUs.Modules.Localization;
using TownOfUs.Roles.Crewmate;

#pragma warning disable SA1313 

namespace TouMegaChujoweExtension.Patches.Roles.Trapper;

/// <summary>
/// Patches to rename the existing Trapper role (ground traps) to Revealer.
/// </summary>
[HarmonyPatch]
public static class RenameTrapperToRevealerPatches
{
    [HarmonyPatch(typeof(TownOfUs.Roles.Crewmate.TrapperRole), nameof(TownOfUs.Roles.Crewmate.TrapperRole.IdPart), MethodType.Getter)]
    [HarmonyPostfix]
    public static void TrapperRoleIdPartPostfix(ref string __result)
    {
        __result = "Revealer";
    }
}














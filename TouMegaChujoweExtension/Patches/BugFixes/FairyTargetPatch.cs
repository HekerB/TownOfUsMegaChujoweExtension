using HarmonyLib;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using TownOfUs.Extensions;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Options;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using TownOfUs.Roles.Other;
using TownOfUs.Utilities;

namespace TouMegaChujoweExtension.Patches.BugFixes;

[HarmonyPatch(typeof(FairyRole), nameof(FairyRole.AssignTargets))]
public static class FairyTargetPatch
{
    public static bool Prefix()
    {
        if (!RoleOptions.IsClassicRoleAssignment)
        {
            return false;
        }

        var evilChance = OptionGroupSingleton<FairyOptions>.Instance.EvilTargetPercent;
        foreach (var fairy in PlayerControl.AllPlayerControls.Where(player =>
                     player != null && !player.HasDied() && player.Data?.Role is FairyRole { Target: null }))
        {
            var candidates = PlayerControl.AllPlayerControls.Where(player =>
                player != null && player.Data != null && !player.Data.Disconnected &&
                !player.IsRole<FairyRole>() && !player.HasDied() &&
                !player.Is(RoleAlignment.NeutralOutlier) && !player.Is(RoleAlignment.NeutralEvil) &&
                !player.HasModifier<ExecutionerTargetModifier>() && !player.HasModifier<AllianceGameModifier>() &&
                !SpectatorRole.TrackedSpectators.Contains(player.GetBestPlayerDenomination())).ToList();

            if (candidates.Count == 0)
            {
                continue;
            }

            // Practice can have no impostors or neutral killers when the evil roll succeeds.
            var preferred = evilChance <= 0f
                ? candidates.Where(player => player.Is(ModdedRoleTeams.Crewmate)).ToList()
                : Random.Shared.Next(100) < evilChance
                    ? candidates.Where(player => player.IsImpostorAligned() || player.Is(RoleAlignment.NeutralKilling)).ToList()
                    : candidates;
            var pool = preferred.Count > 0 ? preferred : candidates;
            FairyRole.RpcSetFairyTarget(fairy, pool[Random.Shared.Next(pool.Count)]);
        }

        return false;
    }
}

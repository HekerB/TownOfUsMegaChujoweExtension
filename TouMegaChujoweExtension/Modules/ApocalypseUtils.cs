using System;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using TouMegaChujoweExtension.Options;
using TouMegaChujoweExtension.Roles.Classic.Neutral;
using TownOfUs.Modules.Localization;
using TownOfUs.Roles.Neutral;
using UnityEngine;
using ExtensionSoulCollectorRole = TouMegaChujoweExtension.Roles.Classic.Neutral.SoulReaperRole;

namespace TouMegaChujoweExtension.Modules;

public static class ApocalypseUtils
{
    public static bool WinsTogetherEnabled =>
        OptionGroupSingleton<ExtensionGameMechanicOptions>.Instance.ApocalypseWinsTogether;

    public static bool RolesKnowEachOther =>
        WinsTogetherEnabled;

    public static bool MeetingChatEnabled =>
        OptionGroupSingleton<ExtensionGeneralOptions>.Instance.ApocalypseMeetingChat;

    public static bool IsApocalypsePlayer(PlayerControl? player)
    {
        return player?.Data?.Role != null && IsApocalypseRole(player.Data.Role);
    }

    public static bool IsApocalypseRole(RoleBehaviour? role)
    {
        if (role == null)
        {
            return false;
        }

        if (role is PlaguebearerRole or PestilenceRole or BakerRole or FamineRole or ExtensionSoulCollectorRole or DeathbringerRole or BerserkerRole)
        {
            return true;
        }

        return string.Equals(role.GetType().Name, "WarRole", StringComparison.Ordinal);
    }

    public static bool AreAllied(PlayerControl? playerA, PlayerControl? playerB)
    {
        return WinsTogetherEnabled &&
               playerA != null &&
               playerB != null &&
               playerA.PlayerId != playerB.PlayerId &&
               IsApocalypsePlayer(playerA) &&
               IsApocalypsePlayer(playerB);
    }

    public static string GetDisplayRoleName(PlayerControl player)
    {
        var role = player.Data?.Role;
        if (role == null)
        {
            return string.Empty;
        }

        return role switch
        {
            BakerRole => MiraLocaleManager.Get("ExtensionRoleBaker", "Baker"),
            FamineRole => MiraLocaleManager.Get("ExtensionRoleFamine", "Famine"),
            ExtensionSoulCollectorRole => MiraLocaleManager.Get("ExtensionRoleSoulCollector", "Soul Collector"),
            DeathbringerRole => MiraLocaleManager.Get("ExtensionRoleDeath", "Death"),
            BerserkerRole berserker => berserker.IsWar
                ? MiraLocaleManager.Get("ExtensionRoleWar", "War")
                : MiraLocaleManager.Get("ExtensionRoleBerserker", "Berserker"),
            _ => role is ICustomRole customRole
                ? customRole.RoleName
                : role.name
        };
    }

    public static Color GetRoleColor(PlayerControl player)
    {
        var role = player.Data?.Role;
        if (role == null)
        {
            return Color.white;
        }

        return role switch
        {
            BakerRole => TouExtensionColors.Baker,
            FamineRole => TouExtensionColors.Famine,
            ExtensionSoulCollectorRole => TouExtensionColors.SoulCollector,
            DeathbringerRole => TouExtensionColors.Death,
            BerserkerRole berserker => berserker.IsWar ? TouExtensionColors.War : TouExtensionColors.Berserker,
            _ => role.TeamColor
        };
    }
}

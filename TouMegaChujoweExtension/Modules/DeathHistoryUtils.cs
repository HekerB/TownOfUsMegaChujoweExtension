using TownOfUs.Modules;
using TownOfUs.Utilities;

namespace TouMegaChujoweExtension.Modules;

public static class DeathHistoryUtils
{
    public static bool IsFullyDead(PlayerControl? player)
    {
        return player != null && player.HasDied() &&
               GameHistory.PlayerStats.TryGetValue(player.PlayerId, out var stats) &&
               !stats.DiedThisRound;
    }
}

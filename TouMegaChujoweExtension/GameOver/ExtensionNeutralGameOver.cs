using MiraAPI.GameEnd;
using MiraAPI.Modifiers;
using MiraAPI.Utilities;
using Object = UnityEngine.Object;
using Reactor.Utilities.Extensions;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using TownOfUs.Extensions;
using TownOfUs.Utilities;
using TouMegaChujoweExtension.Modules;
using UnityEngine;

namespace TouMegaChujoweExtension.GameOver;

/// <summary>
/// Unified game over screen for all neutral roles in the extension.
/// Similar to Mira's NeutralGameOver but tailored for extension roles.
/// </summary>
public sealed class ExtensionNeutralGameOver : CustomGameOver
{
    private Color _roleColor = Color.white;
    private string _winText = "Neutral Wins";

    public override bool VerifyCondition(PlayerControl playerControl, NetworkedPlayerInfo[] winners)
    {
        if (winners == null || winners.Length == 0) return false;

        bool isJackalWin = winners.Any(w => w != null &&
            (w.Role is JackalRole ||
             PlayerControl.AllPlayerControls.ToArray().Any(p => p != null && p.PlayerId == w.PlayerId &&
                 (p.IsRole<JackalRole>() || p.TryGetModifier<SidekickModifier>(out _)))));

        if (isJackalWin)
        {
            _roleColor = TouExtensionColors.Jackal;
            _winText = $"{MiraLocaleManager.Get("ExtensionRoleJackal", "Infiltrator")} {MiraLocaleManager.Get("ExtensionJackalWins", "Wins")}";
            return true;
        }

        var apocalypseWinnerCount = winners.Count(w => w != null && ApocalypseUtils.IsApocalypseRole(w.Role));
        var isApocalypseWin = apocalypseWinnerCount > 1 &&
                (NeutralExtensionWinCondition.IsApocalypseAllianceWon || ApocalypseUtils.WinsTogetherEnabled);
        if (isApocalypseWin)
        {
            _roleColor = TouExtensionColors.Death;
            _winText = MiraLocaleManager.Get("ExtensionApocalypseWins", "Apocalypse Wins");
            return true;
        }

        var firstWinner = winners[0];
        if (firstWinner?.Role == null) return true;

        var role = firstWinner.Role;
        _roleColor = role.TeamColor;

        _winText = role switch
        {
            PopeRole => $"{MiraLocaleManager.Get("ExtensionRolePope", "Pope")} {MiraLocaleManager.Get("ExtensionPopeWins", "Wins")}",
            PelicanRole => $"{MiraLocaleManager.Get("ExtensionRolePelican", "Pelican")} {MiraLocaleManager.Get("ExtensionPelicanWins", "Wins")}",
            PirateRole => $"{MiraLocaleManager.Get("ExtensionRolePirate", "Pirate")} {MiraLocaleManager.Get("ExtensionPirateWins", "Wins")}",
            LawyerRole => MiraLocaleManager.Get("ExtensionLawyerWins", "Lawyer & Client Win"),
            TouMegaChujoweExtension.Roles.Classic.Neutral.InnocentRole => $"{MiraLocaleManager.Get("ExtensionRoleInnocent", "Innocent")} {MiraLocaleManager.Get("ExtensionInnocentWins", "Wins")}",
            BountyHunterRole => $"{MiraLocaleManager.Get("ExtensionRoleBountyHunter", "Bounty Hunter")} {MiraLocaleManager.Get("ExtensionBountyHunterWins", "Wins")}",
            JokerRole => $"{MiraLocaleManager.Get("ExtensionRoleJoker", "Joker")} {MiraLocaleManager.Get("ExtensionJokerWins", "Wins")}",
            BakerRole or FamineRole => MiraLocaleManager.Get("ExtensionBakerFamineWins", "Baker / Famine Wins"),
            TouMegaChujoweExtension.Roles.Classic.Neutral.SoulReaperRole or DeathbringerRole => MiraLocaleManager.Get("ExtensionSoulCollectorDeathWins", "Soul Collector / Death Wins"),
            BerserkerRole => MiraLocaleManager.Get("ExtensionBerserkerWarWins", "Berserker / War Wins"),
            WarRole => MiraLocaleManager.Get("ExtensionBerserkerWarWins", "Berserker / War Wins"),
            _ => ExtensionLocale.GetParsed("ExtensionNeutralWinsFormat", "{0} Wins").Replace("{0}", role.GetRoleName())
        };

        return true;
    }

    public override void AfterEndGameSetup(EndGameManager endGameManager)
    {
        endGameManager.BackgroundBar.material.SetColor("_Color", _roleColor);
        SetWinningFaction(_roleColor, _winText);

        var text = Object.Instantiate(endGameManager.WinText, endGameManager.WinText.transform.parent);
        text.text = $"<size=4>{_winText}!</size>";
        text.color = _roleColor;

        var pos = endGameManager.WinText.transform.localPosition;
        pos.y = 1.5f;
        pos += Vector3.down * 0.15f;

        text.transform.localScale = Vector3.one;
        text.transform.localPosition = pos;
    }

    private static void SetWinningFaction(Color color, string text)
    {
        GameHistory.WinningFaction = $"<color=#{color.ToHtmlStringRGBA()}>{text}</color>";
    }
}

using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using System.Text;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles.Neutral;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using TownOfUs;
using UnityEngine;


namespace TouMegaChujoweExtension.Roles.Classic.Neutral;

public sealed class BountyHunterRole(IntPtr cppPtr)
    : NeutralRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable, IContinuesGame
{
    public DoomableType DoomHintType => DoomableType.Fearmonger;
    public static string LocaleKey => "BountyHunter";
    public string RoleName => TouLocale.Get($"ExtensionRole{LocaleKey}");
    public string RoleDescription => TouLocale.GetParsed($"ExtensionRole{LocaleKey}IntroBlurb");
    public string RoleLongDescription => TouLocale.GetParsed($"ExtensionRole{LocaleKey}TabDescription");
    public string GetAdvancedDescription()
    {
        return TouLocale.GetParsed($"ExtensionRole{LocaleKey}WikiDescription") +
               MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            return
            [
                new(TouLocale.GetParsed($"ExtensionRole{LocaleKey}Hunt", "Hunt"),
                    TouLocale.GetParsed($"ExtensionRole{LocaleKey}KillWikiDescription"),
                    TouCrewAssets.OfficerShootSprite)
            ];
        }
    }
    public Color RoleColor => TouExtensionColors.BountyHunter;
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;
    public RoleAlignment RoleAlignment => RoleAlignment.NeutralEvil;
    public bool HasImpostorVision => OptionGroupSingleton<BountyHunterOptions>.Instance.HasImpostorVision;
    public bool HasWon { get; set; }
    public PlayerControl? CurrentTarget { get; set; }
    public byte? LastTargetPlayerId { get; set; }
    public int KillsDone { get; set; }
    public bool TargetKilledThisRound { get; set; }
    public bool Hunting { get; set; }
    public bool IntroFinished { get; set; }
    public float IntroFinishTime { get; set; }
    public bool MetWinCon => HasWon;

    public bool ContinuesGame => !Player.HasDied()
        && OptionGroupSingleton<BountyHunterOptions>.Instance.WinMode == BountyHunterWinMode.LeavesInVictory
        && Helpers.GetAlivePlayers().Count > 1;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = TouExtensionIcons.BountyHunterRoleIcon,
        IntroSound = TouExtensionAudio.BountyHunterIntroSound,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        OptionsScreenshot = TouBanners.NeutralRoleBanner,
    };

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var stringB = ITownOfUsRole.SetNewTabText(this);
        var needed = (int)OptionGroupSingleton<BountyHunterOptions>.Instance.TargetsToKill.Value;
        var done = KillsDone;

        _ = stringB.AppendFormat(
            TownOfUsPlugin.Culture,
            "\n" + TouLocale.GetParsed("ExtensionBHTabTargetsKilled", "Targets Killed: {0} / {1}"),
            done,
            needed
        );

        if (CurrentTarget != null && Hunting)
        {
            _ = stringB.AppendFormat(
                TownOfUsPlugin.Culture,
                "\n" + TouLocale.GetParsed("ExtensionBHTabCurrentTarget", "Current Target: {0}"),
                CurrentTarget.Data.PlayerName
            );
        }

        return stringB;
    }

    [HideFromIl2Cpp]
    public bool WinConditionMet()
    {
        if (!HasWon)
            return false;

        if (OptionGroupSingleton<BountyHunterOptions>.Instance.WinMode != BountyHunterWinMode.SoloWin)
            return false;

        return true;
    }

    public void OffsetButtons()
    {
        var canVent = LocalSettingsTabSingleton<TownOfUs.TouLocalTabButtons>.Instance.OffsetButtonsToggle.Value;
        var bounty = MiraAPI.Hud.CustomButtonSingleton<BountyHunterKillButton>.Instance;
        Reactor.Utilities.Coroutines.Start(MiscUtils.CoMoveButtonIndex(bounty, !canVent));
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        HasWon = false;
        CurrentTarget = null;
        LastTargetPlayerId = null;
        KillsDone = 0;
        TargetKilledThisRound = false;
        Hunting = false;
        IntroFinished = false;
        IntroFinishTime = 0f;

        if (player.AmOwner)
        {
            OffsetButtons();
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);

        if (targetPlayer.AmOwner)
        {
            ClearArrowModifiers();
        }

        if (!Player.HasModifier<BasicGhostModifier>() && HasWon)
        {
            Player.AddModifier<BasicGhostModifier>();
        }
    }

    public void ClearArrowModifiers()
    {
        var players = ModifierUtils.GetPlayersWithModifier<BountyHunterArrowModifier>();
        foreach (var player in players)
        {
            if (player.TryGetModifier<BountyHunterArrowModifier>(out var arrow) && arrow.Owner == Player)
            {
                player.RemoveModifier(arrow);
            }
        }
    }

    public void AssignNewTarget(byte? excludedPlayerId = null)
    {
        ClearArrowModifiers();

        if (Player == null || Player.Data == null || Player.Data.IsDead) return;

        var candidates = PlayerControl.AllPlayerControls.ToArray()
            .Where(p => p != null
                        && p.Data != null
                        && !p.Data.IsDead
                        && !p.Data.Disconnected
                        && p.PlayerId != Player.PlayerId
                        && (excludedPlayerId == null || p.PlayerId != excludedPlayerId)
                        && (!p.TryGetModifier<ChildModifier>(out var child) || child.IsAdult))
            .ToList();

        if (candidates.Count > 1 && CurrentTarget != null)
        {
            var filtered = candidates.Where(p => p.PlayerId != CurrentTarget.PlayerId).ToList();
            if (filtered.Count > 0)
                candidates = filtered;
        }

        if (candidates.Count == 0)
        {
            CurrentTarget = null;
            LastTargetPlayerId = null;
            return;
        }
        var weightedCandidates = new List<PlayerControl>();
        foreach (var p in candidates)
        {
            int weight = 100;
            var role = p.GetTownOfUsRole();
            if (p.IsImpostorAligned() || (role != null && (role.RoleAlignment == TownOfUs.Roles.RoleAlignment.NeutralKilling ||
                                                           role.RoleAlignment == TownOfUs.Roles.RoleAlignment.NeutralEvil ||
                                                           role.RoleAlignment == TownOfUs.Roles.RoleAlignment.NeutralBenign)))
            {
                weight = 110;
            }

            for (int i = 0; i < weight; i++)
            {
                weightedCandidates.Add(p);
            }
        }

        CurrentTarget = weightedCandidates[UnityEngine.Random.Range(0, weightedCandidates.Count)];
        LastTargetPlayerId = CurrentTarget.PlayerId;
        TargetKilledThisRound = false;

        if (Player.AmOwner && CurrentTarget != null)
        {
            CurrentTarget.AddModifier<BountyHunterArrowModifier>(Player, TouExtensionColors.BountyHunter);
        }
    }

    public void OnTargetKilled(byte? excludedPlayerId = null)
    {
        if (HasWon) return;

        KillsDone++;
        TargetKilledThisRound = true;

        var opts = OptionGroupSingleton<BountyHunterOptions>.Instance;
        var needed = (int)opts.TargetsToKill.Value;

        if (KillsDone >= needed)
        {
            HasWon = true;
            BountyHunterSystem.HasWon = true;
            var isSolo = opts.WinMode == BountyHunterWinMode.SoloWin;
            BountyHunterSystem.GameEndedByBH = isSolo;
            ClearArrowModifiers();

            if (Player.AmOwner)
            {
                RpcBountyHunterWin(Player);
            }
            return;
        }

        if (Player.AmOwner)
        {
            AssignNewTarget(excludedPlayerId);
        }
    }

    public override void OnDeath(DeathReason reason)
    {
        RoleBehaviourStubs.OnDeath(this, reason);
        ClearArrowModifiers();
        Hunting = false;
    }

    public override bool CanUse(IUsable usable)
    {
        if (!GameManager.Instance.LogicUsables.CanUse(usable, Player)) return false;
        var console = usable.TryCast<Console>()!;
        return console == null || console.AllowImpostor;
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        if (!HasWon)
            return false;

        var winMode = OptionGroupSingleton<BountyHunterOptions>.Instance.WinMode;
        if (winMode == BountyHunterWinMode.LeavesInVictory)
            return true;

        return BountyHunterSystem.GameEndedByBH;
    }

    [MethodRpc((uint)Networking.ExtensionRpc.BountyHunterWin)]
    public static void RpcBountyHunterWin(PlayerControl player)
    {
        BountyHunterSystem.HasWon = true;
        var isSolo = OptionGroupSingleton<BountyHunterOptions>.Instance.WinMode == BountyHunterWinMode.SoloWin;
        BountyHunterSystem.GameEndedByBH = isSolo;

        if (player?.Data?.Role is BountyHunterRole bh)
        {
            bh.HasWon = true;
            bh.ClearArrowModifiers();

            if (OptionGroupSingleton<BountyHunterOptions>.Instance.WinMode == BountyHunterWinMode.LeavesInVictory)
            {
                ShowLeavesInVictoryNotification(player);

                if (player.AmOwner)
                {
                    TownOfUs.Modules.GameHistory.RpcUpdateLocalDeathHandler(
                        player,
                        player,
                        "DiedToWinning",
                        TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound,
                        TownOfUs.Modules.DeathHandlerOverride.SetFalse,
                        lockInfo: TownOfUs.Modules.DeathHandlerOverride.SetTrue);
                    player.RpcPlayerExile();
                }
            }
        }
    }

    private static void ShowLeavesInVictoryNotification(PlayerControl player)
    {
        var text = player.AmOwner
            ? TouLocale.Get("ExtensionBHLeavesInVictorySelf",
                "You completed every bounty and left victorious!")
            : TouLocale.Get("ExtensionBHLeavesInVictoryOthers",
                "The Bounty Hunter, <player>, completed every bounty and left victorious!")
                .Replace("<player>", player.Data.PlayerName);

        try
        {
            var notif = Helpers.CreateAndShowNotification(
                $"<b>{text}</b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: TouExtensionIcons.BountyHunterRoleIcon.LoadAsset());
            notif?.AdjustNotification();
        }
        catch
        {
            HudManager.Instance?.Notifier.AddDisconnectMessage(text);
        }
    }

    [MethodRpc((uint)Networking.ExtensionRpc.BountyHunterShowMisKill)]
    public static void RpcShowBountyHunterMisKillText(PlayerControl victim, PlayerControl bh)
    {
        if (victim != null)
        {
            TownOfUs.Modules.GameHistory.UpdatePlayerDeathData(
                victim,
                TouLocale.Get("BountyHunterWrongVictim", "Wrong Victim"),
                roundOfDeath: TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound,
                diedThisRound: TownOfUs.Modules.DeathHandlerOverride.SetTrue,
                killedBy: "null",
                lockInfo: TownOfUs.Modules.DeathHandlerOverride.SetTrue);
        }

        if (bh != null)
        {
            TownOfUs.Modules.GameHistory.UpdatePlayerDeathData(
                bh,
                TouLocale.Get("DiedToSuicideBountyHunter", "Guild Execution"),
                roundOfDeath: TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound,
                diedThisRound: TownOfUs.Modules.DeathHandlerOverride.SetTrue,
                killedBy: "null",
                lockInfo: TownOfUs.Modules.DeathHandlerOverride.SetTrue);

            if (bh.AmOwner)
            {
                var alertMsg = TouLocale.Get("BountyHunterWrongVictimAlert", "You broke the pact with the Guild and died!");
                Helpers.CreateAndShowNotification($"<b><color=#{ColorUtility.ToHtmlStringRGBA(Palette.ImpostorRed)}>{alertMsg}</color></b>", Color.white, new Vector3(0f, 1.5f, -20f), spr: TouExtensionIcons.BountyHunterRoleIcon.LoadAsset());
            }
        }

        if (victim != null && victim.AmOwner)
        {
            var victimMsg = TouLocale.Get("BountyHunterWrongVictimAlertTarget", "The Bounty Hunter tried to kill the wrong target and was executed!");
            Helpers.CreateAndShowNotification($"<b>{victimMsg}</b>", Color.white, new Vector3(0f, 1.5f, -20f));
        }
    }
}

using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using System.Reflection;
using System.Text;
using System;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modifiers;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles.Neutral;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using TownOfUs;
using MiraAPI.Hud;
using TownOfUs.Buttons;
using TouMegaChujoweExtension.Buttons.Classic.Neutral;
using TouMegaChujoweExtension.Patches.Roles.Shifter;
using UnityEngine;

namespace TouMegaChujoweExtension.Roles.Classic.Neutral;

public sealed class ShifterRole(IntPtr cppPtr) : NeutralRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable
{
    public DoomableType DoomHintType => DoomableType.Trickster;
    public static string LocaleKey => "Shifter";
    public string RoleName => TouLocale.Get($"ExtensionRole{LocaleKey}");
    public string RoleDescription => TouLocale.GetParsed($"ExtensionRole{LocaleKey}IntroBlurb");
    public string RoleLongDescription => TouLocale.GetParsed($"ExtensionRole{LocaleKey}TabDescription");
    public string GetAdvancedDescription()
    {
        return TouLocale.GetParsed($"ExtensionRole{LocaleKey}WikiDescription") +
               MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities =>
    [
        new(TouLocale.GetParsed("ExtensionRoleShifterShift", "Shift"),
            TouLocale.GetParsed("ExtensionRoleShifterShiftWikiDescription",
                "Select a player to steal their role."),
            TouNeutAssets.ShiftSprite)
    ];

    public Color RoleColor => TouExtensionColors.Shifter;
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;
    public RoleAlignment RoleAlignment => RoleAlignment.NeutralBenign;

    [HideFromIl2Cpp]
    public byte PendingTargetId { get; set; } = byte.MaxValue;

    [HideFromIl2Cpp]
    public ushort PendingStolenRoleId { get; set; } = ushort.MaxValue;

    [HideFromIl2Cpp]
    public bool ShiftUsed { get; set; }

    public CustomRoleConfiguration Configuration => new(this)
    {
        CanUseVent = false,
        IntroSound = TouAudio.NoisemakerIntroSound,
        Icon = TouRoleIcons.Shifter,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        OptionsScreenshot = TouBanners.NeutralRoleBanner,
    };

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var stringB = ITownOfUsRole.SetNewTabText(this);
        if (PendingTargetId != byte.MaxValue)
        {
            var target = MiscUtils.PlayerById(PendingTargetId);
            if (target != null)
            {
                var hexColor = ColorUtility.ToHtmlStringRGB(TouExtensionColors.Shifter);
                stringB.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"<b>Pending Target: <color=#{hexColor}>{target.Data.PlayerName}</color> (Will be stolen)</b>");
            }
        }
        else
        {
            stringB.AppendLine("No target selected.");
        }

        return stringB;
    }

    public bool WinConditionMet()
    {
        return false;
    }

    public void OffsetButtons()
    {
        var canVent = LocalSettingsTabSingleton<TownOfUs.TouLocalTabButtons>.Instance.OffsetButtonsToggle.Value;
        var shift = MiraAPI.Hud.CustomButtonSingleton<ShifterShiftButton>.Instance;
        Reactor.Utilities.Coroutines.Start(MiscUtils.CoMoveButtonIndex(shift, !canVent));
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        PendingTargetId = byte.MaxValue;
        PendingStolenRoleId = ushort.MaxValue;
        ShiftUsed = false;

        if (player.AmOwner)
        {
            OffsetButtons();
            HudManager.Instance.ImpostorVentButton.graphic.sprite = TouAssets.VentSprite.LoadAsset();
            HudManager.Instance.ImpostorVentButton.buttonLabelText.SetOutlineColor(RoleColor);
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);

        if (targetPlayer.AmOwner)
        {
            HudManager.Instance.ImpostorVentButton.graphic.sprite = TouAssets.VentSprite.LoadAsset();
            HudManager.Instance.ImpostorVentButton.buttonLabelText.SetOutlineColor(TownOfUsColors.Impostor);
        }
    }

    public override bool CanUse(IUsable usable)
    {
        return GameManager.Instance.LogicUsables.CanUse(usable, Player);
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        if (OptionGroupSingleton<ShifterOptions>.Instance.WinsWithCrew)
        {
            return !Player.HasDied() && (gameOverReason is GameOverReason.CrewmatesByVote or GameOverReason.CrewmatesByTask);
        }
        return false;
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);

        if (!AmongUsClient.Instance.AmHost)
            return;

        if (ShiftUsed || Player.HasDied() || PendingTargetId == byte.MaxValue)
            return;

        var target = MiscUtils.PlayerById(PendingTargetId);

        if (target == null || target.HasDied() || target.Data?.Role == null)
        {
            RpcCancelShift(Player);
            return;
        }
        if (target.HasModifier<TownOfUs.Modifiers.Crewmate.WardenFortifiedModifier>() ||
            target.HasModifier<TownOfUs.Modifiers.FirstDeadShield>() ||
            target.HasModifier<TownOfUs.Modifiers.Crewmate.ClericBarrierModifier>() ||
            !IsValidShiftTarget(target))
        {
            RpcCancelShift(Player);
            return;
        }

        ushort stolenRoleId = target.Data.Role is ICustomRole customRole
            ? RoleId.Get(customRole.GetType())
            : (ushort)target.Data.Role.Role;

        if (stolenRoleId == ushort.MaxValue)
        {
            RpcCancelShift(Player);
            return;
        }

        var options = OptionGroupSingleton<ShifterOptions>.Instance;
        ushort becomeRoleId = options.ShiftedBecomes switch
        {
            ShiftedBecomesOption.Amnesiac => RoleId.Get<AmnesiacRole>(),
            ShiftedBecomesOption.Jester => RoleId.Get<JesterRole>(),
            ShiftedBecomesOption.Survivor => RoleId.Get<SurvivorRole>(),
            ShiftedBecomesOption.Mercenary => RoleId.Get<MercenaryRole>(),
            ShiftedBecomesOption.Shifter => RoleId.Get<ShifterRole>(),
            ShiftedBecomesOption.Crewmate => (ushort)RoleTypes.Crewmate,
            _ => (ushort)RoleTypes.Crewmate
        };
        RpcExecuteShift(Player, target, becomeRoleId, stolenRoleId);
    }

    [HideFromIl2Cpp]
    public static bool IsValidShiftTarget(PlayerControl target)
    {
        if (target == null)
            return false;

        if (target.IsImpostorAligned())
            return false;

        if (target.Is(RoleAlignment.NeutralKilling) || target.Is(RoleAlignment.NeutralEvil) || target.Is(RoleAlignment.NeutralOutlier))
            return false;

        if (target.HasModifier<EgotistModifier>() || target.HasModifier<CrewpostorModifier>())
            return false;

        if (target.Is(RoleAlignment.NeutralBenign))
            return OptionGroupSingleton<ShifterOptions>.Instance.CanShiftNeutralBenign;

        return true;
    }

    [MethodRpc((uint)Networking.ExtensionRpc.ShifterSetTarget)]
    public static void RpcSetShiftTarget(PlayerControl shifter, byte targetId)
    {
        if (shifter.Data?.Role is not ShifterRole shifterRole)
            return;

        shifterRole.PendingTargetId = targetId;

        if (AmongUsClient.Instance.AmHost)
        {
            var target = MiscUtils.PlayerById(targetId);
            if (target?.Data?.Role != null)
            {
                if (target.Data.Role is ICustomRole customRole)
                    shifterRole.PendingStolenRoleId = RoleId.Get(customRole.GetType());
                else
                    shifterRole.PendingStolenRoleId = (ushort)target.Data.Role.Role;
            }
        }
    }

    [MethodRpc((uint)Networking.ExtensionRpc.ShifterExecuteShift)]
    public static void RpcExecuteShift(PlayerControl shifter, PlayerControl target, ushort becomeRoleId, ushort stolenRoleId)
    {
        if (shifter == null || target == null || shifter.Data?.Role is not ShifterRole wasShifterRole)
        {
            return;
        }

        wasShifterRole.ShiftUsed = true;
        wasShifterRole.PendingTargetId = byte.MaxValue;
        wasShifterRole.PendingStolenRoleId = ushort.MaxValue;

        var options = OptionGroupSingleton<ShifterOptions>.Instance;
        var targetModifiers = target.GetModifiers<BaseModifier>().ToList();
        var stolenModifierTypes = new List<Type>();

        if (options.StealModifiers)
        {
            foreach (var modifier in targetModifiers)
            {
                if (modifier == null) continue;
                if (modifier is AllianceGameModifier) continue;
                if (modifier is not (UniversalGameModifier or TouGameModifier)) continue;

                var modType = modifier.GetType();
                stolenModifierTypes.Add(modType);
                target.RemoveModifier(modType);
            }
        }

        target.ChangeRole(becomeRoleId);

        foreach (var modifier in target.GetModifiers<BaseModifier>().ToList())
        {
            if (modifier == null) continue;
            var type = modifier.GetType();
            var typeName = type.Name;
            var typeFullName = type.FullName ?? string.Empty;

            bool shouldRemove = typeName.Contains("Assassin", StringComparison.OrdinalIgnoreCase) ||
                               typeName.Contains("Imitator", StringComparison.OrdinalIgnoreCase) ||
                               typeName.Contains("Phantom", StringComparison.OrdinalIgnoreCase) ||
                               typeName.Contains("Amnesiac", StringComparison.OrdinalIgnoreCase) ||
                               typeFullName.Contains("Assassin", StringComparison.OrdinalIgnoreCase) ||
                               typeFullName.Contains("Imitator", StringComparison.OrdinalIgnoreCase);

            if (!shouldRemove)
            {
                var mn = modifier.ModifierName ?? string.Empty;
                if (mn.Contains("Assassin", StringComparison.OrdinalIgnoreCase) ||
                    mn.Contains("Imitator", StringComparison.OrdinalIgnoreCase))
                {
                    shouldRemove = true;
                }
            }

            if (shouldRemove)
            {
                target.RemoveModifier(type);
            }
        }

        shifter.ChangeRole(stolenRoleId);

        foreach (var modType in stolenModifierTypes.Where(modType => !shifter.HasModifier(modType)))
        {
            shifter.AddModifier(modType);
        }

        if (shifter.Data?.Role is ShifterRole newShifterRole)
        {
            newShifterRole.ShiftUsed = true;
            newShifterRole.PendingTargetId = byte.MaxValue;
            newShifterRole.PendingStolenRoleId = ushort.MaxValue;
        }

        if (target.AmOwner)
        {
            ShifterStolenRoleMeetingIntroPatch.QueueForLocalPlayer();
        }

        if (shifter.AmOwner)
        {
            PirateDuelSystem.FlashScreen(TouExtensionColors.Shifter, 0.5f, 0.3f);
            ShowShifterNotification($"You stole {target.Data?.PlayerName ?? "Unknown"}'s role!");
        }
    }

    [MethodRpc((uint)Networking.ExtensionRpc.ShifterCancelShift)]
    public static void RpcCancelShift(PlayerControl shifter)
    {
        if (shifter.Data?.Role is not ShifterRole shifterRole)
            return;
        shifterRole.PendingTargetId = byte.MaxValue;
        shifterRole.PendingStolenRoleId = ushort.MaxValue;
        if (shifter.AmOwner)
            ShowShifterNotification("Shift cancelled.");
    }

    [MethodRpc((uint)Networking.ExtensionRpc.ShifterDie)]
    public static void RpcShifterDie(PlayerControl shifter)
    {
        if (shifter.Data?.Role is not ShifterRole)
            return;
        if (AmongUsClient.Instance.AmHost)
            shifter.RpcCustomMurder(shifter);
        if (shifter.AmOwner)
            ShowShifterNotification("You tried to shift an invalid target and died!");
    }
    private static void ShowShifterNotification(string text)
    {
        try
        {
            var notif = Helpers.CreateAndShowNotification(
                text,
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: TouRoleIcons.Shifter.LoadAsset());
            notif?.AdjustNotification();
        }
        catch
        {
            HudManager.Instance?.Notifier.AddDisconnectMessage(text);
        }
    }
}

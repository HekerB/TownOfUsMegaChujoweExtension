using HarmonyLib;
using InnerNet;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using TouMegaChujoweExtension.Roles.Classic.Crewmate;
using TownOfUs.Assets;
using TownOfUs.Utilities;
using MiraAPI.GameOptions;
using TouMegaChujoweExtension.Options.Roles.Crewmate;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using TownOfUs.Modules.Localization;
using TownOfUs.Options;
using TownOfUs.Extensions;
using Reactor.Utilities.Extensions;
using MiraAPI.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using TownOfUs.Buttons;
using MiraAPI.Events.Vanilla.Meeting;

using TouMegaChujoweExtension.Assets;

namespace TouMegaChujoweExtension.Modules;

[MiraAPI.Events.RegisterEventContainer]
public static class GardenerSystem
{
    private static readonly Dictionary<byte, ActiveGarden> ActiveGardens = [];
    private static float _lastCleanupTime;

    private static readonly List<AttackLog> PendingAttackLogs = [];

    public class AttackLog
    {
        public byte OwnerId { get; set; }
        public byte AttackerId { get; set; }
        public byte TargetId { get; set; }
        public bool Killed { get; set; }
    }

    public static void RemoveGarden(byte ownerId)
    {
        if (ActiveGardens.TryGetValue(ownerId, out var garden))
        {
            if (garden.Visual != null) UnityEngine.Object.Destroy(garden.Visual);
            ActiveGardens.Remove(ownerId);
        }
    }

    public class ActiveGarden
    {
        public Vector2 Position { get; set; }
        public float Radius { get; set; }
        public byte OwnerId { get; set; }
        public GameObject? Visual { get; set; }
    }

    public static bool IsInAnyGarden(PlayerControl? player)
    {
        if (player == null || player.Data == null || player.Data.IsDead) return false;
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started) return false;

        foreach (var garden in ActiveGardens.Values)
        {
            if (garden == null) continue;
            
            var pos = player.GetTruePosition();
            if (Vector2.Distance(pos, garden.Position) <= garden.Radius)
            {
                return true;
            }
        }
        return false;
    }

    public static void SetGarden(byte ownerId, Vector2 position, float radius)
    {
        if (ActiveGardens.TryGetValue(ownerId, out var oldGarden) && oldGarden.Visual != null)
        {
            UnityEngine.Object.Destroy(oldGarden.Visual);
        }

        GameObject? visual = null;
        if (PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.PlayerId == ownerId)
        {
            visual = CreateGardenVisual(position, radius);
        }

        ActiveGardens[ownerId] = new ActiveGarden
        {
            Position = position,
            Radius = radius,
            OwnerId = ownerId,
            Visual = visual
        };
    }

    private static GameObject CreateGardenVisual(Vector2 position, float radius)
    {
        var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "Garden Visual";

        // Set position with a slight Z and Y sorting offset
        sphere.transform.position = new Vector3(position.x, position.y, position.y / 1000f + 0.005f);

        // Scale perfectly matching the actual radius (diameter = radius * 2)
        sphere.transform.localScale = new Vector3(radius * 2f, radius * 2f, radius * 2f);

        // Remove the collider so players don't bump into it
        var collider = sphere.GetComponent<SphereCollider>();
        if (collider != null)
        {
            UnityEngine.Object.Destroy(collider);
        }

        // Apply Gardener's custom transparent material
        var meshRenderer = sphere.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            try
            {
                meshRenderer.material = TouExtensionAnims.GardenerMaterial;
            }
            catch { /* fallback */ }
        }

        return sphere;
    }

    public static void ClearAll()
    {
        PendingAttackLogs.Clear();
        foreach (var garden in ActiveGardens.Values)
        {
            if (garden.Visual != null)
            {
                UnityEngine.Object.Destroy(garden.Visual);
            }
        }
        ActiveGardens.Clear();
        _lastCleanupTime = Time.time;
    }

    public static void RecordAttackLog(byte ownerId, byte attackerId, byte targetId, bool killed)
    {
        PendingAttackLogs.Add(new AttackLog { OwnerId = ownerId, AttackerId = attackerId, TargetId = targetId, Killed = killed });
    }

    public static void HandleAttackNotification(byte ownerId, byte attackerId, byte targetId, bool killed)
    {
        if (PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.PlayerId == ownerId)
        {
            var attacker = MiscUtils.PlayerById(attackerId);
            var target = MiscUtils.PlayerById(targetId);
            var role = attacker?.Data?.Role;
            string attackerRole = "Someone";
            if (role != null)
            {
                attackerRole = role.GetRoleName();
                if (string.IsNullOrWhiteSpace(attackerRole) || attackerRole == "Unknown")
                {
                    attackerRole = role.GetType().Name.Replace("Role", "").Replace("RoleBehaviour", "");
                }
            }
            string targetName = target?.Data?.PlayerName ?? "someone";
            var options = OptionGroupSingleton<GardenerOptions>.Instance;

            string msg;
            if (options.Feedback)
            {
                msg = killed
                   ? ExtensionLocale.GetParsed("ExtensionGardenerAttackKilledFeedback", $"Player {targetName} was eliminated in your garden!").Replace("{0}", targetName)
                   : ExtensionLocale.GetParsed("ExtensionGardenerAttackBlockedFeedback", $"Player {targetName} was attacked in your garden!").Replace("{0}", targetName);
            }
            else
            {
                msg = killed
                   ? MiraLocaleManager.Get("ExtensionGardenerAttackKilled", "Someone was killed in your garden!")
                   : MiraLocaleManager.Get("ExtensionGardenerAttackBlocked", "An attack was blocked in your garden!");
            }

            var title = $"<color=#{TouExtensionColors.Gardener.ToHtmlStringRGBA()}>{MiraLocaleManager.Get("ExtensionRoleGardenerFeedbackTitle", "Gardener Feedback")}</color>";
            MiscUtils.AddFakeChat(PlayerControl.LocalPlayer.Data, title, msg, false, true);
        }
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    public static class GameEndPatch
    {
        public static void Postfix() => ClearAll();
    }

    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Begin))]
    public static class GameStartPatch
    {
        public static void Postfix() => ClearAll();
    }

    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
    public static class IntroImpostorStartPatch
    {
        public static void Postfix() => ClearAll();
    }

    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginCrewmate))]
    public static class IntroCrewmateStartPatch
    {
        public static void Postfix() => ClearAll();
    }

    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Start))]
    public static class LobbyStartPatch
    {
        public static void Postfix() => ClearAll();
    }

    [RegisterEvent]
    public static void BeforeMurderEventHandler(BeforeMurderEvent @event)
    {
        try
        {
            if (@event.Source == null || @event.Target == null || MeetingHud.Instance != null || ExileController.Instance != null) return;

            bool targetInGarden = IsInAnyGarden(@event.Target);

            if (targetInGarden)
            {
                @event.Cancel();

                if (@event.Source.AmOwner)
                {
                    @event.Source.SetKillTimer(@event.Source.GetKillCooldown());

                    if (HudManager.Instance != null && HudManager.Instance.KillButton != null)
                    {
                        HudManager.Instance.KillButton.SetTarget(null);
                    }

                    foreach (var button in MiraAPI.Hud.CustomButtonManager.Buttons)
                    {
                        if (button == null || !button.Enabled(@event.Source.Data.Role) || button is not IKillButton) continue;
                        button.Timer = button.Cooldown;
                    }

                    var garden = ActiveGardens.Values.FirstOrDefault(g =>
                        Vector2.Distance(@event.Target.GetTruePosition(), g.Position) <= g.Radius);

                    if (garden != null)
                    {
                        var owner = MiscUtils.PlayerById(garden.OwnerId);
                        if (owner != null)
                        {
                            GardenerRole.RpcGardenerAttackNotify(owner, @event.Source.PlayerId, @event.Target.PlayerId, false);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[TOUMCE] Exception in Gardener BeforeMurderEventHandler: {ex}");
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(MiraAPI.Events.Vanilla.Meeting.StartMeetingEvent _)
    {
        if (PendingAttackLogs.Count == 0) return;

        var localId = PlayerControl.LocalPlayer?.PlayerId;
        foreach (var log in PendingAttackLogs)
        {
            if (log.OwnerId != localId) continue;
            HandleAttackNotification(log.OwnerId, log.AttackerId, log.TargetId, log.Killed);
        }
        PendingAttackLogs.Clear();
    }


    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static class HudManagerUpdatePatch
    {
        public static void Postfix()
        {
            if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started) return;

            // Only run cleanup every 0.1s - light on CPU
            if (Time.time - _lastCleanupTime >= 0.1f)
            {
                _lastCleanupTime = Time.time;

                foreach (var id in ActiveGardens.Keys.ToArray())
                {
                    var alive = false;
                    foreach (var player in PlayerControl.AllPlayerControls)
                    {
                        if (player != null && player.PlayerId == id && player.Data != null && !player.Data.IsDead && player.Data.Role is GardenerRole)
                        {
                            alive = true;
                            break;
                        }
                    }

                    if (alive) continue;
                    if (ActiveGardens.TryGetValue(id, out var g))
                    {
                        if (g.Visual != null) UnityEngine.Object.Destroy(g.Visual);
                        ActiveGardens.Remove(id);
                    }
                }
            }
        }
    }
}

using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using System.Text;
using TownOfUs.Modules.Localization;
using TownOfUs.Options;
using TownOfUs.Utilities;
using TownOfUs;
using UnityEngine;

namespace TouMegaChujoweExtension.Patches.Roles.Pope;

[HarmonyPatch]
public static class PopeMeetingPatch
{
    private static float _lastUpdate;

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Update))]
    [HarmonyPostfix]
    public static void UpdatePostfix(MeetingHud __instance)
    {
        if (UnityEngine.Time.time - _lastUpdate < 0.2f) return;
        _lastUpdate = UnityEngine.Time.time;
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data == null) return;
    }

    private static PlayerControl? GetDeathNoteTarget()
    {
        foreach (var pc in PlayerControl.AllPlayerControls)
        {
            if (pc.TryGetModifier<DeathNoteModifier>(out var dnMod))
            {
                return dnMod.CursedTarget;
            }
        }
        return null;
    }

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void StartPostfix()
    {
        var sabId = (SystemTypes)PopeJudgementSystem.SabotageId;
        if (ShipStatus.Instance == null || !ShipStatus.Instance.Systems.ContainsKey(sabId)) return;

        var sabotage = ShipStatus.Instance.Systems[sabId].Cast<PopeJudgementSystem>();
        if (!sabotage.IsActive) return;

        var reportBuilder = new StringBuilder();
        var popeName = MiraLocaleManager.Get("ExtensionRolePope");
        var text = ExtensionLocale.GetParsed("ExtensionRolePopeGlobalWarning")
            .Replace("<role>", $"#{popeName.ToLowerInvariant().Replace(" ", "-")}");

        reportBuilder.Append(TownOfUsPlugin.Culture,
            $"{text.Replace("<time>", $"{(int)sabotage.TimeRemaining + 1}")}");

        var report = reportBuilder.ToString();

        if (HudManager.Instance && report.Length > 0)
        {
            var title = $"<color=#{ColorUtility.ToHtmlStringRGBA(TouExtensionColors.Pope)}>{MiraLocaleManager.Get("ExtensionRolePopeMessageTitle")}</color>";
            MiscUtils.AddFakeChat(PlayerControl.LocalPlayer.Data, title, report, false, true);
        }
    }
}























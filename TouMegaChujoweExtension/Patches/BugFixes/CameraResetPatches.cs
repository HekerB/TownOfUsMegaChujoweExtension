using HarmonyLib;
using UnityEngine;
using MiraAPI.Hud;
using TouMegaChujoweExtension.Buttons.Classic.Crewmate;
using TouMegaChujoweExtension.Buttons.Classic.Impostor;
using TouMegaChujoweExtension.Modules;

namespace TouMegaChujoweExtension.Patches.BugFixes;

[HarmonyPatch]
public static class CameraResetPatches
{
    public static void ResetCameraAndShadows()
    {
        try
        {
            InverterCameraBehaviour.ResetCameraImmediate();
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            var inverterBtn = CustomButtonSingleton<InverterDisorientButton>.Instance;
            if (inverterBtn != null)
            {
                inverterBtn.CloseMenu();
            }
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            var falconBtn = CustomButtonSingleton<FalconZoomButton>.Instance;
            if (falconBtn != null)
            {
                falconBtn.ResetCooldownAndOrEffect();
            }
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            var sniperBtn = CustomButtonSingleton<SniperShootButton>.Instance;
            if (sniperBtn != null)
            {
                sniperBtn.ResetCooldownAndOrEffect();
            }
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            foreach (var cam in Camera.allCameras.Where(cam => cam != null))
            {
                cam.orthographicSize = 3f;
            }
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            if (HudManager.Instance != null && HudManager.Instance.ShadowQuad != null)
            {
                HudManager.Instance.ShadowQuad.gameObject.SetActive(true);
            }
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }

        try
        {
            ResolutionManager.ResolutionChanged?.Invoke(
                (float)Screen.width / Screen.height, Screen.width, Screen.height, Screen.fullScreen);
        }
        catch (System.Exception ex)
        {
            Debug(ex.Message);
        }
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyPostfix]
    public static void OnGameEndPostfix()
    {
        ResetCameraAndShadows();
    }

    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    [HarmonyPostfix]
    public static void LobbyBehaviourStartPostfix()
    {
        ResetCameraAndShadows();
    }

    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.OnDestroy))]
    [HarmonyPostfix]
    public static void ShipStatusOnDestroyPostfix()
    {
        ResetCameraAndShadows();
    }

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void MeetingHudStartPostfix()
    {
        ResetCameraAndShadows();
    }
}

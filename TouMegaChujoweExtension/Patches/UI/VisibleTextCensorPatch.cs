using HarmonyLib;

namespace TouMegaChujoweExtension.Patches.UI;

[HarmonyPatch(typeof(MiraLocaleManager), nameof(MiraLocaleManager.Get), typeof(MiraLanguage), typeof(string), typeof(string))]
public static class VisibleTextCensorPatch
{
    public static void Postfix(ref string __result)
    {
        __result = TouMegaChujoweExtensionPlugin.CensorVisibleText(__result);
    }
}

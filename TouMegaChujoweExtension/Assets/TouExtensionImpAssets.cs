using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;
using UnityEngine;

namespace TouMegaChujoweExtension.Assets;

public static class TouExtensionImpAssets
{

    private const string ShortPath = "TouMegaChujoweExtension.Resources.Buttons";
    private const string HackerPath = "TouMegaChujoweExtension.Resources.Hacker";
    public static LoadableAsset<Sprite> SpellButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.SpellButton.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> LanternButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.LanternButton.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerDownloadButtonSprite { get; } = new LoadableResourceAsset($"{HackerPath}.hackerdownload.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerJamButtonSprite { get; } = new LoadableResourceAsset($"{HackerPath}.HackerJam.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerDeviceGenericSprite { get; } = new LoadableResourceAsset($"{HackerPath}.evilcamera.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerAdminSkeldSprite { get; } = new LoadableResourceAsset($"{HackerPath}.eviladminskeld.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerAdminMiraSprite { get; } = new LoadableResourceAsset($"{HackerPath}.eviladminmira.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerAdminPolusSprite { get; } = new LoadableResourceAsset($"{HackerPath}.eviladminpolus.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerAdminAirshipSprite { get; } = new LoadableResourceAsset($"{HackerPath}.eviladminairship.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerAdminSubmergedSprite { get; } = new LoadableResourceAsset($"{HackerPath}.eviladminsubmerged.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerCamerasSprite { get; } = new LoadableResourceAsset($"{HackerPath}.evilcamera.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerDoorLogSprite { get; } = new LoadableResourceAsset($"{HackerPath}.evildoorlog.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> HackerVitalsSprite { get; } = new LoadableResourceAsset($"{HackerPath}.evilvitals.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> InjectorInjectButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Inject_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> DeceiveButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.DecieveButton.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> ConcealButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.ConcealButton.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> RcCarSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.RC-XD_Icon.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 50f);
    public static LoadableAsset<Sprite> RcXdDeployButton { get; } = TouImpAssets.MarkSprite;
    public static LoadableAsset<Sprite> RcXdDetonateButton { get; } = TouImpAssets.HexBombSprite;
    public static LoadableAsset<Sprite> PoisonButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Poison_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
    public static LoadableAsset<Sprite> VineButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Vine_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 220f);
    public static LoadableAsset<Sprite> SniperShootButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Vine_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 220f);
    public static LoadableAsset<Sprite> NoAbilityButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.NoAbilityButton.png", typeof(TouMegaChujoweExtensionPlugin).Assembly);
    public static LoadableAsset<Sprite> PoisonedButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Poisoned_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
    public static LoadableAsset<Sprite> KamikazeSuicideButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Suicide_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 170f);
    public static LoadableAsset<Sprite> DetonatorAttachSprite { get; } = TouImpAssets.PursueSprite;
    public static LoadableAsset<Sprite> DetonatorDetonateSprite { get; } = TouImpAssets.RecallSprite;
    public static LoadableAsset<Sprite> InverterDisorientButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Inverter_Disorient_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
}











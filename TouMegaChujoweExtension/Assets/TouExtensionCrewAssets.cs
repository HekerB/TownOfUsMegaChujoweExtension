using MiraAPI.Utilities.Assets;
using System.Linq;
using UnityEngine;

namespace TouMegaChujoweExtension.Assets
{
    public static class TouExtensionCrewAssets
    {
        private const string ShortPath = "TouMegaChujoweExtension.Resources.Buttons";
        public static LoadableAsset<Sprite> DecoyButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Decoy_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> EvokerBlindButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.BlindButton_Icon.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> GuardButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Guard_Icon.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 200f);
        public static LoadableAsset<Sprite> BacklashButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.guardczycos.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> GuardShieldSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Anims.Guard_Anim_Front.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 150f);
        public static LoadableAsset<Sprite> ZoomOutButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Zoom_Out_Icon.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 400f);
        public static LoadableAsset<Sprite> ZoomInButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Zoom_Out_Icon.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 400f);
        public static LoadableAsset<Sprite> StakeButtonIcon { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.VH_Stake_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 350f);
        public static LoadableAsset<Sprite> DoctorInjectButtonSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Doctor_Inject_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> PortalSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.portal.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> PortalPlaceButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.PortalMaker.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 100f);
        public static LoadableAsset<Sprite> GardenerButtonSprite { get; } = new LoadableResourceAsset("TouMegaChujoweExtension.Resources.Buttons.Gardener_Button.png", typeof(TouMegaChujoweExtensionPlugin).Assembly, 200f);
    }
}

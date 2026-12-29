using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using Object = UnityEngine.Object;
using Reactor.Networking.Attributes;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles.Impostor;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Roles.Classic.Impostor;

public sealed class CharlatanRole(IntPtr cppPtr) : ImpostorRole(cppPtr), IExtensionRole, IWikiDiscoverable, IDoomable
{
    public DoomableType DoomHintType => DoomableType.Trickster;
    public string LocaleKey => "Charlatan";
    public string RoleName => MiraLocaleManager.Get($"ExtensionRole{LocaleKey}");
    public string RoleDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}IntroBlurb");
    public string RoleLongDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}TabDescription");

    public string GetAdvancedDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}WikiDescription") + MiscUtils.AppendOptionsText(GetType());
    }

    public Color RoleColor => TouExtensionColors.Charlatan;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorSupport;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        Icon = TouExtensionIcons.CharlatanRole,
        IntroSound = TouAudio.NoisemakerIntroSound,
        OptionsScreenshot = TouExtensionBanners.CharlatanBanner,
    };

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            var abilities = new List<CustomButtonWikiDescription>();
            var options = OptionGroupSingleton<CharlatanOptions>.Instance;

            if (options.DeceiveEnabled)
            {
                abilities.Add(new(
                    ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}Deceive", "Deceive"),
                    ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}DeceiveWikiDescription"),
                    TouExtensionImpAssets.DeceiveButtonSprite));
            }

            abilities.Add(new(
                ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}Conceal", "Conceal"),
                ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}ConcealWikiDescription"),
                TouExtensionImpAssets.ConcealButtonSprite));

            return abilities;
        }
    }

    public void LobbyStart()
    {
        CharlatanConcealSystem.ClearAll();
        CharlatanDeceiveSystem.ClearAll();
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        CharlatanConcealSystem.ClearForPlayer(targetPlayer.PlayerId);
        CharlatanDeceiveSystem.ClearForPlayer(targetPlayer.PlayerId);
    }

    [MethodRpc((uint)ExtensionRpc.CharlatanConceal)]
    public static void RpcCharlatanConceal(PlayerControl charlatan, byte bodyId)
    {
        if (charlatan?.Data?.Role is not CharlatanRole)
        {
            return;
        }

        var body = Object.FindObjectsOfType<DeadBody>().FirstOrDefault(x => x.ParentId == bodyId);
        if (body == null)
        {
            return;
        }

        var bodyPlayer = MiscUtils.PlayerById(bodyId);
        if (bodyPlayer != null)
        {
            MiscUtils.RemovePet(bodyPlayer);
        }

        var options = OptionGroupSingleton<CharlatanOptions>.Instance;
        CharlatanConcealSystem.ConcealBody(charlatan.PlayerId, bodyId, options.ConcealDelay);
    }
}

















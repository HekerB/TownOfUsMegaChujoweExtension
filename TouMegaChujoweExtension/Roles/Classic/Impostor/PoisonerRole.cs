using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace TouMegaChujoweExtension.Roles.Classic.Impostor;

public sealed class PoisonerRole(IntPtr cppPtr) : ImpostorRole(cppPtr), IExtensionRole, IWikiDiscoverable, IDoomable
{
    public DoomableType DoomHintType => DoomableType.Insight;
    public string LocaleKey => "Poisoner";
    public string RoleName => MiraLocaleManager.Get($"ExtensionRole{LocaleKey}");
    public string RoleDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}IntroBlurb");
    public string RoleLongDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}TabDescription");

    public string GetAdvancedDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}WikiDescription") + MiscUtils.AppendOptionsText(GetType());
    }

    public Color RoleColor => Palette.ImpostorRed;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorPower;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        Icon = TouRoleIcons.Poisoner,
        IntroSound = TouAudio.ViperIntroSound,
        CanUseVent = OptionGroupSingleton<PoisonerOptions>.Instance.CanVent,
        OptionsScreenshot = TouBanners.ImpostorRoleBanner,
    };

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities =>
    [
        new(
            ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}Poison", "Poison"),
            ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}PoisonWikiDescription"),
            TouExtensionImpAssets.PoisonButtonSprite),
        new(
            ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}Vine", "Vine"),
            ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}VineWikiDescription"),
            TouExtensionImpAssets.VineButtonSprite)
    ];

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
    }

    [MethodRpc((uint)ExtensionRpc.PoisonerPoisonTarget)]
    public static void RpcPoisonTarget(PlayerControl poisoner, byte targetId)
    {
        var target = MiscUtils.PlayerById(targetId);
        if (target == null || target.Data.IsDead) return;
        PoisonSystem.StartPoison(poisoner.PlayerId, targetId);
    }
	
    [MethodRpc((uint)ExtensionRpc.PoisonerPlayDeathAnim)]
    public static void RpcPlayDeathAnim(PlayerControl sender, byte targetId)
    {
        PoisonDeathAnimSystem.TriggerDeathAnimation(targetId);
    }

    [MethodRpc((uint)ExtensionRpc.PoisonerVineTarget)]
    public static void RpcVineTarget(PlayerControl poisoner, byte targetId)
    {
        var target = MiscUtils.PlayerById(targetId);
        if (target == null || target.Data.IsDead) return;
        PoisonSystem.StartVine(poisoner.PlayerId, targetId);
    }

    [MethodRpc((uint)ExtensionRpc.PoisonerKillTarget)]
    public static void RpcPoisonKill(PlayerControl poisoner, byte targetId)
    {
    }

    [MethodRpc((uint)ExtensionRpc.PoisonerCleanse)]
    public static void RpcPoisonerCleanse(PlayerControl sender, byte targetId)
    {
        PoisonSystem.CleanseTarget(targetId);
    }
}

using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Interfaces;
using TownOfUs.Modules.Localization;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using UnityEngine;

namespace TouMegaChujoweExtension.Roles.Classic.Crewmate;

public sealed class ForestallerRole(IntPtr cppPtr) : CrewmateRole(cppPtr), IExtensionRole, IWikiDiscoverable, IDoomable, IGuessable, IUnguessable
{
    public bool CanBeGuessed => Player == null || !Modules.ForestallerSystem.IsForestallerRevealed(Player.PlayerId);
    public DoomableType DoomHintType => DoomableType.Insight;
    public string LocaleKey => "Forestaller";
    public string RoleName => MiraLocaleManager.Get($"ExtensionRole{LocaleKey}", "Forestaller");
    public string RoleDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}IntroBlurb");
    public string RoleLongDescription => ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}TabDescription");

    public string GetAdvancedDescription()
    {
        return ExtensionLocale.GetParsed($"ExtensionRole{LocaleKey}WikiDescription") + TownOfUs.Utilities.MiscUtils.AppendOptionsText(GetType());
    }

    public Color RoleColor => TouExtensionColors.Forestaller;
    public MiraAPI.Roles.ModdedRoleTeams Team => MiraAPI.Roles.ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateSupport;

    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = TouExtensionIcons.ForestallerRoleIcon,
        IntroSound = TownOfUs.Assets.TouAudio.EngineerIntroSound,
        OptionsScreenshot = TouBanners.CrewmateRoleBanner,
    };

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        Modules.ForestallerSystem.ClearForPlayer(targetPlayer.PlayerId);
    }

    [HideFromIl2Cpp]
    public void CheckTaskRequirements()
    {
        Modules.ForestallerSystem.TryActivateIfCompletedAllTasks(Player);
    }

    public bool IsGuessable => Player == null || !Modules.ForestallerSystem.IsForestallerRevealed(Player.PlayerId);
    public RoleBehaviour AppearAs => this;
}

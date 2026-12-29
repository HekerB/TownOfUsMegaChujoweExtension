using TownOfUs.Modules.Wiki;
using MiraAPI.Roles;
using TownOfUs.Roles;

namespace TouMegaChujoweExtension.Roles;

public interface IExtensionRole : ITownOfUsRole
{
    string LocaleKey { get; }

    string ICustomRole.IdPrefix => "TouMegaChujoweExtension.Role";
    string ICustomRole.IdPart => GetType().Name;
    string ICustomRole.RoleNameLocale => $"ExtensionRole{LocaleKey}";
    string ICustomRole.RoleDescriptionLocale => $"ExtensionRole{LocaleKey}IntroBlurb";
    string ICustomRole.RoleLongDescriptionLocale => $"ExtensionRole{LocaleKey}TabDescription";
    string ICustomRole.RoleWikiDescriptionLocale => $"ExtensionRole{LocaleKey}WikiDescription";
    string ICustomRole.RoleWikiDescription => this is IWikiDiscoverable wiki
        ? wiki.GetAdvancedDescription()
        : RoleLongDescription;
}

using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Modifiers.Types;
using MiraAPI.Modifiers;
using TownOfUs.Interfaces;

namespace TouMegaChujoweExtension.Modifiers.Neutral;

public sealed class PelicanSwallowedModifier : BaseModifier, IUntransportable
{
    public override string ModifierName => "Swallowed";
    public override bool HideOnUi => true;

    [HideFromIl2Cpp]
    public byte PelicanId { get; set; }

    public override void OnDeactivate()
    {
        if (Player != null)
        {
            Player.Visible = true;
            Player.moveable = true;
        }
    }
}













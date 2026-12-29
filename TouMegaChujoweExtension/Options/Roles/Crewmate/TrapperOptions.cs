using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using TownOfUs.Modules.Localization;

namespace TouMegaChujoweExtension.Options.Roles.Crewmate;

public sealed class TrapperOptions : AbstractOptionGroup<VentTrapperRole>
{
    public override string GroupName => MiraLocaleManager.Get("ExtensionRoleTrapper", "Trapper");

    [ModdedNumberOption("ExtensionOptionTrapperTrapCooldown", 1f, 60f, 1f, MiraNumberSuffixes.Seconds)]
    public float TrapCooldown { get; set; } = 25f;

    [ModdedNumberOption("ExtensionOptionTrapperMaxTraps", 0f, 15f, 1f, MiraNumberSuffixes.None, "0", true)]
    public float MaxTraps { get; set; } = 3f;

    [ModdedEnumOption<VentTrapTargets>("ExtensionOptionTrapperTrapTargets", allowedValues: null, values: ["ExtensionOptionTrapperTrapTargetsEnumImpostors", "ExtensionOptionTrapperTrapTargetsEnumImpostorsAndNeutrals", "ExtensionOptionTrapperTrapTargetsEnumAll"])]
    public VentTrapTargets TrapTargets { get; set; } = VentTrapTargets.ImpostorsAndNeutrals;

    [ModdedEnumOption<TrapperArrowTarget>("ExtensionOptionTrapperArrowTarget", allowedValues: null, values: ["ExtensionOptionTrapperArrowTargetEnumVent", "ExtensionOptionTrapperArrowTargetEnumPerson"])]
    public TrapperArrowTarget ArrowTarget { get; set; } = TrapperArrowTarget.Vent;

    [ModdedNumberOption("ExtensionOptionTrapperTrappeduration", 0.5f, 15f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float Trappeduration { get; set; } = 4f;

    [ModdedNumberOption("ExtensionOptionTrapperArrowDuration", 0.5f, 15f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ArrowDuration { get; set; } = 4.5f;

    [ModdedNumberOption("ExtensionOptionTrapperTrapRoundsLast", 0f, 15f, 1f, MiraNumberSuffixes.None, "0", true)]
    public float TrapRoundsLast { get; set; } = 3f;
}

public enum VentTrapTargets
{
    Impostors,
    ImpostorsAndNeutrals,
    All
}

public enum TrapperArrowTarget
{
    Vent,
    Person
}















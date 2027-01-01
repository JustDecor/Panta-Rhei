using Content.Shared.Damage;

namespace Content.JustDecor.Server.Alchemy.Components;

/// <summary>
/// Structure that is being slowly corroded by alchemical acid.
/// </summary>
[RegisterComponent]
public sealed partial class AcidCorrodingComponent : Component
{
    [DataField]
    public TimeSpan ExpiresAt;

    [DataField]
    public TimeSpan NextDamageAt;

    [DataField]
    public DamageSpecifier DamagePerSecond = new();
}

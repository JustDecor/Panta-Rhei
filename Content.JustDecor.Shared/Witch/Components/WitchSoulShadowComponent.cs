using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Witch.Components;

[RegisterComponent]
public sealed partial class WitchSoulShadowComponent : Component
{
    [DataField]
    public float Interval = 0.2f;

    [DataField]
    public EntProtoId TrailPrototype = "WitchSoulShadowTrail";

    public TimeSpan NextTrail;
}

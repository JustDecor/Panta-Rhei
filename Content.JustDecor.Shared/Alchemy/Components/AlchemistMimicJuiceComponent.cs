using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Alchemy.Components;

[RegisterComponent]
public sealed partial class AlchemistMimicJuiceComponent : Component
{
    [DataField]
    public EntProtoId ProjectorPrototype = "PirateMimicJuiceProjector";

    [DataField]
    public float SearchRadius = 6f;

    [DataField]
    public List<EntProtoId> FallbackPrototypes =
    [
        "Crowbar",
        "Wrench",
        "Screwdriver",
        "Wirecutter",
    ];

    public EntityUid? ProjectorEntity;
}

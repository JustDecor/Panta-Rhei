using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Missions.Components;

[RegisterComponent, EntityCategory("Spawner")]
public sealed partial class MissionSpawnerComponent : Component
{
    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public List<EntProtoId> Prototypes { get; set; } = [];

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public List<EntProtoId> GameRules { get; set; } = [];

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public float Chance { get; set; } = 1f;

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public bool SpawnAll { get; set; }

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public float Offset { get; set; }

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField]
    public bool DeleteAfterSpawn { get; set; }

    [DataField]
    public bool Spawned;
}

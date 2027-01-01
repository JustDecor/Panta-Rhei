namespace Content.JustDecor.Server.Alchemy.Components;

/// <summary>
/// Tracks how much philosopher stone a humanoid has metabolized toward the next species shift.
/// </summary>
[RegisterComponent]
public sealed partial class PhilosopherStoneSpeciesMemoryComponent : Component
{
    [DataField]
    public bool TriggerReady = true;

    [DataField]
    public float AccumulatedIntake;

    [DataField]
    public bool PendingShift;
}

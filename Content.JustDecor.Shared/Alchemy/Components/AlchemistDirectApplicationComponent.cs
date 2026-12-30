using Content.Shared.Chemistry.Reagent;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Alchemy.Components;

[RegisterComponent]
public sealed partial class AlchemistDirectApplicationComponent : Component
{
    [DataField]
    public ProtoId<ReagentPrototype> AcidReagent = "AlchemistAcid";

    [DataField]
    public ProtoId<ReagentPrototype> PhilosopherStoneReagent = "AlchemistPhilosopherStone";

    [DataField]
    public float AcidDamage = 8f;
}

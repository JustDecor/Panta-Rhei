using Content.Shared.Chemistry.Reagent;
using Content.Shared.EntityEffects;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Alchemy.EntityEffects;

[UsedImplicitly, DataDefinition]
public sealed partial class PhilosopherStoneEffect : EntityEffectBase<PhilosopherStoneEffect>
{
    [DataField]
    public ProtoId<ReagentPrototype> Reagent = "AlchemistPhilosopherStone";

    [DataField]
    public float SpeciesShiftThreshold = 15f;

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
    {
        return null;
    }
}

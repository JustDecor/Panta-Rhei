using Content.Shared.EntityEffects;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Alchemy.EntityEffects;

[UsedImplicitly, DataDefinition]
public sealed partial class PhilosopherStoneEffect : EntityEffectBase<PhilosopherStoneEffect>
{
    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
    {
        return null;
    }
}

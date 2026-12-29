using Content.Shared.EntityEffects;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Witch.EntityEffects;

[UsedImplicitly, DataDefinition]
public sealed partial class CleanseWitchEffects : EntityEffectBase<CleanseWitchEffects>
{
    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
    {
        return null;
    }
}

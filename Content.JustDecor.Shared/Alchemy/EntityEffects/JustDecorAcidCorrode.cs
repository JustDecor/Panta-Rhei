using Content.Shared.EntityEffects;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.Alchemy.EntityEffects;

[UsedImplicitly, DataDefinition]
public sealed partial class JustDecorAcidCorrode : EntityEffectBase<JustDecorAcidCorrode>
{
    [DataField]
    public float CausticDamage = 6f;

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
    {
        return null;
    }
}

using Content.JustDecor.Server.Alchemy.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Alchemy.Systems;

/// <summary>
/// Applies acid damage over time to structures corroded by alchemical acid.
/// </summary>
public sealed class AcidCorrodingSystem : EntitySystem
{
    private static readonly TimeSpan DamageInterval = TimeSpan.FromSeconds(1);

    [Dependency] private readonly DamageableSystem _damageable = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;
        var query = EntityQueryEnumerator<AcidCorrodingComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (now >= comp.ExpiresAt)
            {
                RemComp<AcidCorrodingComponent>(uid);
                continue;
            }

            if (now < comp.NextDamageAt)
                continue;

            comp.NextDamageAt = now + DamageInterval;

            if (!TryComp<DamageableComponent>(uid, out var damageable))
                continue;

            _damageable.TryChangeDamage((uid, damageable), comp.DamagePerSecond, true, origin: uid);
        }
    }

}

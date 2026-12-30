using Content.JustDecor.Server.Alchemy.Components;
using Content.Server.Polymorph.Systems;
using Content.Shared.Humanoid;
using Content.Shared.Polymorph;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Server.Alchemy.Systems;

/// <summary>
/// Applies the philosopher stone species shift outside of the metabolism tick,
/// because polymorphing spawns and deletes entities.
/// </summary>
public sealed class PhilosopherStoneSpeciesSystem : EntitySystem
{
    private static readonly ProtoId<PolymorphPrototype> PhilosopherStoneVulpkaninPolymorph = "JustDecorPhilosopherStoneVulpkanin";

    [Dependency] private readonly PolymorphSystem _polymorph = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var pending = new List<EntityUid>();
        var query = EntityQueryEnumerator<PhilosopherStoneSpeciesMemoryComponent>();
        while (query.MoveNext(out var uid, out var memory))
        {
            if (!memory.PendingShift)
                continue;

            memory.PendingShift = false;
            pending.Add(uid);
        }

        foreach (var uid in pending)
        {
            if (TerminatingOrDeleted(uid))
                continue;

            if (HasComp<PhilosopherStoneVulpkaninComponent>(uid))
            {
                _polymorph.Revert(uid);
                continue;
            }

            if (!HasComp<HumanoidProfileComponent>(uid))
                continue;

            var child = _polymorph.PolymorphEntity(uid, PhilosopherStoneVulpkaninPolymorph);
            if (child is { } vulpkanin)
                EnsureComp<PhilosopherStoneVulpkaninComponent>(vulpkanin);
        }
    }
}

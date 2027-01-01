using System.Numerics;
using Content.JustDecor.Shared.Alchemy.Components;
using Content.Shared.Item;
using Robust.Shared.Network;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Timing;

namespace Content.JustDecor.Shared.Alchemy.Systems;

public sealed class GravityPotionSystem : EntitySystem
{
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;
    [Dependency] private readonly INetManager _net = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_net.IsClient)
            return;

        var query = EntityQueryEnumerator<GravityPotionComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (_timing.CurTime < comp.NextUpdate)
                continue;

            comp.NextUpdate = _timing.CurTime + TimeSpan.FromSeconds(comp.Interval);
            var origin = _xform.GetWorldPosition(uid);

            foreach (var nearby in _lookup.GetEntitiesInRange(uid, comp.Radius, LookupFlags.Dynamic | LookupFlags.Sundries))
            {
                if (nearby == uid
                    || !HasComp<ItemComponent>(nearby)
                    || !TryComp<PhysicsComponent>(nearby, out var physics)
                    || physics.BodyType == BodyType.Static)
                    continue;

                var displacement = origin - _xform.GetWorldPosition(nearby);
                var distance = displacement.Length();
                if (distance < 0.1f)
                    continue;

                var impulse = Vector2.Normalize(displacement)
                    * (comp.PullStrength / MathF.Max(distance, 0.75f))
                    * physics.Mass;
                _physics.ApplyLinearImpulse(nearby, impulse, body: physics);
            }
        }
    }
}

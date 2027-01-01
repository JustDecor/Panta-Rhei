using Content.JustDecor.Shared.Witch.Components;
using Content.Shared.Movement.Events;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Witch.Systems;

public sealed class WitchSoulShadowSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WitchSoulShadowComponent, MoveEvent>(OnMove);
    }

    private void OnMove(Entity<WitchSoulShadowComponent> ent, ref MoveEvent args)
    {
        if (args.OldPosition == args.NewPosition)
            return;

        if (_timing.CurTime < ent.Comp.NextTrail)
            return;

        ent.Comp.NextTrail = _timing.CurTime + TimeSpan.FromSeconds(ent.Comp.Interval);
        Spawn(ent.Comp.TrailPrototype, args.OldPosition);
    }
}

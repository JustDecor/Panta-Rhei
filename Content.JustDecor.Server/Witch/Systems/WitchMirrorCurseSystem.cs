using Content.JustDecor.Shared.Witch.Components;
using Content.Shared.Eye;
using Content.Shared.Interaction;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Players;
using Robust.Shared.Player;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Witch.Systems;

public sealed class WitchMirrorCurseSystem : EntitySystem
{
    private static readonly TimeSpan RetargetDelay = TimeSpan.FromSeconds(0.4);

    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedEyeSystem _eye = default!;
    [Dependency] private readonly SharedInteractionSystem _interaction = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly IRobustRandom _random = default!;

    private readonly Dictionary<EntityUid, CurseState> _states = [];

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WitchMirrorCurseComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<WitchMirrorCurseComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnStartup(Entity<WitchMirrorCurseComponent> ent, ref ComponentStartup args)
    {
        if (!HasComp<ActorComponent>(ent.Owner)
            || !TryComp<EyeComponent>(ent.Owner, out var eye))
            return;

        var state = new CurseState { PreviousTarget = eye.Target };
        _states[ent.Owner] = state;
        TryUpdateTarget(ent, eye, state);
    }

    private void OnShutdown(Entity<WitchMirrorCurseComponent> ent, ref ComponentShutdown args)
    {
        if (!_states.Remove(ent.Owner, out var state))
            return;

        if (TryComp<EyeComponent>(ent.Owner, out var eye))
            _eye.SetTarget(ent.Owner, state.PreviousTarget, eye);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<WitchMirrorCurseComponent, EyeComponent>();
        while (query.MoveNext(out var uid, out var comp, out var eye))
        {
            if (!_states.TryGetValue(uid, out var state) || _timing.CurTime < state.NextRetarget)
                continue;

            if (!HasComp<ActorComponent>(uid))
                continue;

            TryUpdateTarget((uid, comp), eye, state);
        }
    }

    private void TryUpdateTarget(Entity<WitchMirrorCurseComponent> ent, EyeComponent eye, CurseState state)
    {
        state.NextRetarget = _timing.CurTime + RetargetDelay;

        if (state.CurrentTarget is { } current && IsValidTarget(ent, current))
        {
            var currentView = GetViewTarget(current);
            if (eye.Target != currentView)
                _eye.SetTarget(ent.Owner, currentView, eye);

            return;
        }

        if (!TryFindTarget(ent, out var target))
        {
            state.CurrentTarget = null;
            if (eye.Target != state.PreviousTarget)
                _eye.SetTarget(ent.Owner, state.PreviousTarget, eye);

            return;
        }

        state.CurrentTarget = target;
        _eye.SetTarget(ent.Owner, GetViewTarget(target), eye);
    }

    private bool TryFindTarget(Entity<WitchMirrorCurseComponent> ent, out EntityUid target)
    {
        var candidates = new List<EntityUid>();
        foreach (var candidate in _lookup.GetEntitiesInRange(ent, ent.Comp.Range, LookupFlags.Dynamic))
        {
            if (IsValidTarget(ent, candidate))
                candidates.Add(candidate);
        }

        if (candidates.Count > 0)
        {
            target = _random.Pick(candidates);
            return true;
        }

        target = EntityUid.Invalid;
        return false;
    }

    private bool IsValidTarget(Entity<WitchMirrorCurseComponent> ent, EntityUid candidate)
    {
        return candidate != ent.Owner
            && HasComp<MobStateComponent>(candidate)
            && _mobState.IsAlive(candidate)
            && _interaction.InRangeUnobstructed(candidate, ent.Owner, ent.Comp.Range);
    }

    private EntityUid GetViewTarget(EntityUid candidate)
    {
        return TryComp<EyeComponent>(candidate, out var eye) && eye.Target is { } target
            ? target
            : candidate;
    }

    private sealed class CurseState
    {
        public EntityUid? PreviousTarget;
        public EntityUid? CurrentTarget;
        public TimeSpan NextRetarget;
    }
}

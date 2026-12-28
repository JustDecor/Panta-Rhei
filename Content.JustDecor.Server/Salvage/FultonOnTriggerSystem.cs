using Content.JustDecor.Shared.Salvage.Fulton;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Popups;
using Content.Shared.Salvage.Fulton;
using Content.Shared.Stacks;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Salvage.Fulton;

public sealed class FultonOnTriggerSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedStackSystem _stack = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<FultonOnTriggerComponent, MobStateChangedEvent>(OnMobStateChanged);
        SubscribeLocalEvent<FultonOnTriggerComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<FultonOnTriggerComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<FultonOnTriggerComponent, AfterInteractEvent>(OnAfterInteract);
    }

    private void OnAfterInteract(EntityUid uid, FultonOnTriggerComponent component, AfterInteractEvent args)
    {
        if (args.Target is not { } target || args.Handled || !args.CanReach)
            return;

        if (HasComp<FultonBeaconComponent>(target))
        {
            component.Beacon = target;
            Dirty(uid, component);
            _popup.PopupEntity(Loc.GetString("fulton-on-trigger-linked"), target, args.User);
            args.Handled = true;
            return;
        }

        if (!HasComp<MobStateComponent>(target))
            return;

        if (!TryGetBeacon(component.Beacon, out _))
        {
            _popup.PopupEntity(Loc.GetString("fulton-on-trigger-no-beacon"), target, args.User);
            return;
        }

        if (HasComp<FultonOnTriggerComponent>(target))
        {
            _popup.PopupEntity(Loc.GetString("fulton-fultoned"), target, args.User);
            return;
        }

        var newComp = AddComp<FultonOnTriggerComponent>(target);
        newComp.TargetState = component.TargetState;
        newComp.FultonDuration = component.FultonDuration;
        newComp.Beacon = component.Beacon;
        newComp.Removable = component.Removable;
        newComp.Sound = component.Sound;
        newComp.Enabled = true;
        Dirty(target, newComp);

        _popup.PopupEntity(Loc.GetString("fulton-on-trigger-applied"), target, args.User);
        TryActivateCurrentState(target, newComp);

        if (TryComp<StackComponent>(uid, out var stack))
            _stack.TryUse((uid, stack), 1);
        else
            QueueDel(uid);

        args.Handled = true;
    }

    private void OnExamined(EntityUid uid, FultonOnTriggerComponent component, ExaminedEvent args)
    {
        if (!component.Enabled)
            return;

        var stateText = GetMobStateDisplay(component.TargetState);
        args.PushMarkup(Loc.GetString("fulton-on-trigger-examine", ("state", stateText)));
    }

    private void OnMobStateChanged(EntityUid uid, FultonOnTriggerComponent component, MobStateChangedEvent args)
    {
        TryActivate(uid, component, args.NewMobState);
    }

    private void OnMapInit(EntityUid uid, FultonOnTriggerComponent component, MapInitEvent args)
    {
        TryActivateCurrentState(uid, component);
    }

    private void TryActivateCurrentState(EntityUid uid, FultonOnTriggerComponent component)
    {
        if (!component.Enabled || !TryComp<MobStateComponent>(uid, out var mobState))
            return;

        TryActivate(uid, component, mobState.CurrentState);
    }

    private void TryActivate(EntityUid uid, FultonOnTriggerComponent component, MobState newState)
    {
        if (!component.Enabled || newState != component.TargetState || HasComp<FultonedComponent>(uid))
            return;

        var beacon = component.Beacon;
        if (beacon == null && TryComp<FultonComponent>(uid, out var fulton))
            beacon = fulton.Beacon;

        if (!TryGetBeacon(beacon, out var beaconUid))
            return;

        var fultoned = AddComp<FultonedComponent>(uid);
        fultoned.Beacon = beaconUid;
        fultoned.FultonDuration = component.FultonDuration;
        fultoned.NextFulton = _timing.CurTime + component.FultonDuration;
        fultoned.Removeable = component.Removable;
        fultoned.Sound = component.Sound;
        Dirty(uid, fultoned);

        _popup.PopupEntity(Loc.GetString("fulton-on-trigger-popup"), uid, uid);

        // One-shot: remove the trigger component after use.
        RemComp<FultonOnTriggerComponent>(uid);
    }

    private bool TryGetBeacon(EntityUid? beacon, out EntityUid beaconUid)
    {
        beaconUid = EntityUid.Invalid;
        if (beacon is not { } uid || TerminatingOrDeleted(uid))
            return false;

        beaconUid = uid;
        return true;
    }

    private string GetMobStateDisplay(MobState state)
    {
        var key = $"mob-state-{state}";
        return Loc.TryGetString(key, out var localized) ? localized : state.ToString();
    }
}

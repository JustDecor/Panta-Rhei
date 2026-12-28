using Content.JustDecor.Shared.Witch.Components;
using Content.Shared.Stealth;
using Content.Shared.Stealth.Components;

namespace Content.JustDecor.Server.Witch.Systems;

public sealed class WitchInvisibilitySystem : EntitySystem
{
    [Dependency] private readonly SharedStealthSystem _stealth = default!;

    private readonly Dictionary<EntityUid, StealthState> _states = [];

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WitchInvisibilityComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<WitchInvisibilityComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnInit(Entity<WitchInvisibilityComponent> ent, ref ComponentInit args)
    {
        if (_states.ContainsKey(ent.Owner))
            return;

        var hadStealth = TryComp<StealthComponent>(ent.Owner, out var stealth);
        stealth ??= EnsureComp<StealthComponent>(ent.Owner);

        _states[ent.Owner] = new StealthState(hadStealth, stealth.Enabled, _stealth.GetVisibility(ent.Owner, stealth));
        _stealth.SetVisibility(ent.Owner, ent.Comp.Visibility, stealth);
    }

    private void OnShutdown(Entity<WitchInvisibilityComponent> ent, ref ComponentShutdown args)
    {
        if (!_states.Remove(ent.Owner, out var state) || !TryComp<StealthComponent>(ent.Owner, out var stealth))
            return;

        if (!state.HadComponent)
        {
            RemCompDeferred<StealthComponent>(ent.Owner);
            return;
        }

        _stealth.SetEnabled(ent.Owner, state.Enabled, stealth);
        _stealth.SetVisibility(ent.Owner, state.Visibility, stealth);
    }

    private readonly record struct StealthState(bool HadComponent, bool Enabled, float Visibility);
}

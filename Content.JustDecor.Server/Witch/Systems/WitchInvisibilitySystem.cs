using Content.JustDecor.Shared.Witch.Components;
using Content.Shared.Stealth;
using Content.Shared.Stealth.Components;
using Robust.Shared.IoC;

namespace Content.JustDecor.Server.Witch.Systems;

[Access(typeof(SharedStealthSystem))]
public sealed class WitchInvisibilitySystem : EntitySystem
{
    [Dependency] private readonly SharedStealthSystem _stealth = default!;

    private readonly Dictionary<EntityUid, StealthState> _states = new();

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

        var stealthComp = EntityManager.GetComponent<StealthComponent>(ent.Owner);
        _stealth.SetVisibility(ent.Owner, ent.Comp.Visibility, stealthComp);
    }

    private void OnShutdown(Entity<WitchInvisibilityComponent> ent, ref ComponentShutdown args)
    {
        if (!_states.Remove(ent.Owner, out var state) || !TryComp<StealthComponent>(ent.Owner, out var stealth))
            return;

        _stealth.SetVisibility(ent.Owner, state.Visibility, stealth);

        if (!state.HadComponent)
        {
        }
    }

    private readonly record struct StealthState(bool HadComponent, bool Enabled, float Visibility);
}

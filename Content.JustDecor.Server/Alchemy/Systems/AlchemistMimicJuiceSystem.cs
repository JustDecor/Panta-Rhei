using Content.JustDecor.Shared.Alchemy.Components;
using Content.Server.Polymorph.Systems;
using Content.Shared.Item;
using Content.Shared.Polymorph.Components;
using Robust.Shared.Random;

namespace Content.JustDecor.Server.Alchemy.Systems;

public sealed class AlchemistMimicJuiceSystem : EntitySystem
{
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;
    [Dependency] private readonly ChameleonProjectorSystem _chameleon = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly MetaDataSystem _meta = default!;
    [Dependency] private readonly IRobustRandom _random = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AlchemistMimicJuiceComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<AlchemistMimicJuiceComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnInit(Entity<AlchemistMimicJuiceComponent> ent, ref ComponentInit args)
    {
        ApplyDisguise(ent);
    }

    private void OnShutdown(Entity<AlchemistMimicJuiceComponent> ent, ref ComponentShutdown args)
    {
        if (ent.Comp.ProjectorEntity is not { } projector || TerminatingOrDeleted(projector))
            return;

        if (!TerminatingOrDeleted(ent.Owner)
            && TryComp<ChameleonProjectorComponent>(projector, out var projectorComp))
        {
            _chameleon.RevealProjector((projector, projectorComp));
        }

        QueueDel(projector);
    }

    private void ApplyDisguise(Entity<AlchemistMimicJuiceComponent> ent)
    {
        if (HasComp<ChameleonDisguisedComponent>(ent.Owner))
            _chameleon.TryReveal(ent.Owner);

        var projector = Spawn(ent.Comp.ProjectorPrototype, Transform(ent.Owner).Coordinates);
        ent.Comp.ProjectorEntity = projector;

        var (source, temporary) = PickSource(ent);
        if (source is { } sourceUid
            && TryComp<ChameleonProjectorComponent>(projector, out var projectorComp))
        {
            _chameleon.Disguise((projector, projectorComp), ent.Owner, sourceUid);
        }

        if (source is { } lookSource
            && !TerminatingOrDeleted(lookSource)
            && TryComp<ChameleonDisguisedComponent>(ent.Owner, out var disguised))
        {
            var meta = MetaData(lookSource);
            _meta.SetEntityName(disguised.Disguise, meta.EntityName);
            _meta.SetEntityDescription(disguised.Disguise, meta.EntityDescription);
            _appearance.CopyData(lookSource, disguised.Disguise);
        }

        if (temporary && source is { } temp && Exists(temp))
            QueueDel(temp);
    }

    private (EntityUid? Source, bool Temporary) PickSource(Entity<AlchemistMimicJuiceComponent> ent)
    {
        var candidates = new List<EntityUid>();
        foreach (var nearby in _lookup.GetEntitiesInRange(ent.Owner, ent.Comp.SearchRadius, LookupFlags.Dynamic | LookupFlags.Sundries))
        {
            if (nearby != ent.Owner && HasComp<ItemComponent>(nearby))
                candidates.Add(nearby);
        }

        if (candidates.Count > 0)
            return (_random.Pick(candidates), false);

        if (ent.Comp.FallbackPrototypes.Count == 0)
            return (null, false);

        var temp = Spawn(_random.Pick(ent.Comp.FallbackPrototypes), Transform(ent.Owner).Coordinates);
        return (temp, true);
    }
}

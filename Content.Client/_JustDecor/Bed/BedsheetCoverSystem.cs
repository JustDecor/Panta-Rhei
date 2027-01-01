using Content.Client.Buckle;
using Content.Shared.Bed.Components;
using Content.Shared.Buckle.Components;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;

namespace Content.Client.Bed;

/// <summary>
/// Lowers the draw depth of a mob buckled to a bed that has a bedsheet on it.
/// The sheet stays at its normal depth: it is drawn above the buckled mob, but below standing mobs.
/// </summary>
public sealed class BedsheetCoverSystem : EntitySystem
{
    private const LookupFlags Flags = LookupFlags.Dynamic | LookupFlags.Static | LookupFlags.Sundries;

    [Dependency] private readonly EntityLookupSystem _lookup = default!;

    private BuckleSystem? _buckle;
    private BuckleSystem Buckle => _buckle ??= EntityManager.System<BuckleSystem>();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BedsheetCoverSheetComponent, ComponentStartup>(OnSheetChanged);
        SubscribeLocalEvent<BedsheetCoverSheetComponent, MoveEvent>(OnSheetMoved);
        SubscribeLocalEvent<BedsheetCoverSheetComponent, ComponentShutdown>(OnSheetShutdown);
    }

    private void OnSheetChanged(Entity<BedsheetCoverSheetComponent> ent, ref ComponentStartup args)
    {
        RefreshBedsAt(Transform(ent.Owner).Coordinates);
    }

    private void OnSheetShutdown(Entity<BedsheetCoverSheetComponent> ent, ref ComponentShutdown args)
    {
        RefreshBedsAt(Transform(ent.Owner).Coordinates);
    }

    private void OnSheetMoved(Entity<BedsheetCoverSheetComponent> ent, ref MoveEvent args)
    {
        RefreshBedsAt(args.OldPosition);

        // Sheets in hands or inventory are not on the floor.
        if (HasComp<MapGridComponent>(args.NewPosition.EntityId))
            RefreshBedsAt(args.NewPosition);
    }

    /// <summary>
    /// Recomputes mob depth on every cover bed at these coordinates.
    /// </summary>
    private void RefreshBedsAt(EntityCoordinates coordinates)
    {
        // The old position may reference an entity that is already gone, or a map without a broadphase.
        if (!coordinates.IsValid(EntityManager))
            return;

        var xform = Transform(coordinates.EntityId);
        if (xform.MapUid is not { } mapUid || !HasComp<BroadphaseComponent>(mapUid))
            return;

        foreach (var other in _lookup.GetEntitiesIntersecting(coordinates, Flags))
        {
            if (!HasComp<BedsheetCoverComponent>(other) || !TryComp<StrapComponent>(other, out var strap))
                continue;

            foreach (var mob in strap.BuckledEntities)
                Buckle.RefreshBuckledDepth(mob);
        }
    }

    /// <summary>
    /// Gets the draw depth of the sheet lying on the bed, if there is one.
    /// </summary>
    public bool TryGetSheetDepth(EntityUid bed, out int depth)
    {
        depth = 0;
        if (!HasComp<BedsheetCoverComponent>(bed))
            return false;

        foreach (var other in _lookup.GetEntitiesIntersecting(Transform(bed).Coordinates, Flags))
        {
            if (!HasComp<BedsheetCoverSheetComponent>(other))
                continue;

            // Sheets in hands or inventory are not on the floor.
            if (!HasComp<MapGridComponent>(Transform(other).ParentUid))
                continue;

            if (!TryComp<SpriteComponent>(other, out var sprite))
                continue;

            depth = sprite.DrawDepth;
            return true;
        }

        return false;
    }
}

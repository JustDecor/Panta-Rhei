using Content.Client.Buckle;
using Content.Shared.Bed.Components;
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

    /// <summary>
    /// Beds with their buckled mobs.
    /// </summary>
    private readonly Dictionary<EntityUid, HashSet<EntityUid>> _beds = new();

    /// <summary>
    /// Buckled mob to its strap.
    /// </summary>
    private readonly Dictionary<EntityUid, EntityUid> _buckled = new();

    /// <summary>
    /// Sheets that are currently active.
    /// </summary>
    private readonly HashSet<EntityUid> _sheets = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BedsheetCoverComponent, ComponentStartup>(OnBedStartup);
        SubscribeLocalEvent<BedsheetCoverComponent, ComponentShutdown>(OnBedShutdown);
        SubscribeLocalEvent<BedsheetCoverSheetComponent, ComponentStartup>(OnSheetStartup);
        SubscribeLocalEvent<BedsheetCoverSheetComponent, MoveEvent>(OnSheetMoved);
        SubscribeLocalEvent<BedsheetCoverSheetComponent, ComponentShutdown>(OnSheetShutdown);
    }

    private void OnBedStartup(Entity<BedsheetCoverComponent> ent, ref ComponentStartup args)
    {
        _beds.TryAdd(ent.Owner, new HashSet<EntityUid>());
    }

    private void OnBedShutdown(Entity<BedsheetCoverComponent> ent, ref ComponentShutdown args)
    {
        if (!_beds.Remove(ent.Owner, out var mobs))
            return;

        foreach (var mob in mobs)
        {
            _buckled.Remove(mob);
            Buckle.RefreshBuckledDepth(mob);
        }
    }

    /// <summary>
    /// Called by <see cref="BuckleSystem"/> when a mob is buckled.
    /// </summary>
    public void NotifyBuckled(EntityUid mob, EntityUid strap)
    {
        if (_buckled.TryGetValue(mob, out var oldStrap))
        {
            if (oldStrap == strap)
                return;

            if (_beds.TryGetValue(oldStrap, out var oldMobs))
                oldMobs.Remove(mob);
        }

        _buckled[mob] = strap;

        if (_beds.TryGetValue(strap, out var newMobs))
            newMobs.Add(mob);
    }

    /// <summary>
    /// Called by <see cref="BuckleSystem"/> when a mob is unbuckled.
    /// </summary>
    public void NotifyUnbuckled(EntityUid mob)
    {
        if (!_buckled.Remove(mob, out var strap))
            return;

        if (_beds.TryGetValue(strap, out var mobs))
            mobs.Remove(mob);
    }

    private void OnSheetStartup(Entity<BedsheetCoverSheetComponent> ent, ref ComponentStartup args)
    {
        _sheets.Add(ent.Owner);
        RefreshBedsAt(Transform(ent.Owner).Coordinates);
    }

    private void OnSheetShutdown(Entity<BedsheetCoverSheetComponent> ent, ref ComponentShutdown args)
    {
        _sheets.Remove(ent.Owner);
        RefreshBedsAt(Transform(ent.Owner).Coordinates);
    }

    private void OnSheetMoved(Entity<BedsheetCoverSheetComponent> ent, ref MoveEvent args)
    {
        RefreshBedsAt(args.OldPosition);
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
            if (!_beds.TryGetValue(other, out var mobs))
                continue;

            foreach (var mob in mobs)
                Buckle.RefreshBuckledDepth(mob);
        }
    }

    /// <summary>
    /// Gets the draw depth of the sheet lying on the bed, if there is one.
    /// </summary>
    public bool TryGetSheetDepth(EntityUid bed, out int depth)
    {
        depth = 0;
        if (!_beds.ContainsKey(bed))
            return false;

        foreach (var other in _lookup.GetEntitiesIntersecting(Transform(bed).Coordinates, Flags))
        {
            if (!_sheets.Contains(other))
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

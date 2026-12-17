using Content.Client.Bed;
using Content.Client.Rotation;
using Content.Shared.Buckle;
using Content.Shared.Buckle.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Rotation;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;

namespace Content.Client.Buckle;

internal sealed class BuckleSystem : SharedBuckleSystem
{
    [Dependency] private readonly RotationVisualizerSystem _rotationVisualizerSystem = default!;
    [Dependency] private readonly IEyeManager _eye = default!;
    [Dependency] private readonly SharedTransformSystem _xformSystem = default!;
    [Dependency] private readonly SpriteSystem _sprite = default!;
    [Dependency] private readonly BedsheetCoverSystem _bedsheetCover = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BuckleComponent, AppearanceChangeEvent>(OnAppearanceChange);
        SubscribeLocalEvent<StrapComponent, MoveEvent>(OnStrapMoveEvent);
        SubscribeLocalEvent<BuckleComponent, BuckledEvent>(OnBuckledEvent);
        SubscribeLocalEvent<BuckleComponent, UnbuckledEvent>(OnUnbuckledEvent);
        SubscribeLocalEvent<BuckleComponent, AfterAutoHandleStateEvent>(OnBuckleState);
        SubscribeLocalEvent<BuckleComponent, AttemptMobCollideEvent>(OnMobCollide);
    }

    private void OnMobCollide(Entity<BuckleComponent> ent, ref AttemptMobCollideEvent args)
    {
        if (ent.Comp.Buckled)
        {
            args.Cancelled = true;
        }
    }

    private void OnStrapMoveEvent(EntityUid uid, StrapComponent component, ref MoveEvent args)
    {
        // I'm moving this to the client-side system, but for the sake of posterity let's keep this comment:
        // > This is mega cursed. Please somebody save me from Mr Buckle's wild ride

        // The nice thing is its still true, this is quite cursed, though maybe not omega cursed anymore.
        // This code is garbage, it doesn't work with rotated viewports. I need to finally get around to reworking
        // sprite rendering for entity layers & direction dependent sorting.

        // Future notes:
        // Right now this doesn't handle: other grids, other grids rotating, the camera rotation changing, and many other fun rotation specific things
        // The entire thing should be a concern of the engine, or something engine helps to implement properly.
        // Give some of the sprite rotations their own drawdepth, maybe as an offset within the rsi, or something like this
        // And we won't ever need to set the draw depth manually

        if (args.NewRotation == args.OldRotation)
            return;

        foreach (var buckledEntity in component.BuckledEntities)
            UpdateBuckledDepth(buckledEntity, uid);
    }

    /// <summary>
    /// Lower the draw depth of the buckled entity without needing for the strap entity to rotate/move.
    /// Do so when the entity is facing screen-local north, or when a bedsheet lies on the strap.
    /// </summary>
    private void OnBuckledEvent(Entity<BuckleComponent> ent, ref BuckledEvent args)
    {
        _bedsheetCover.NotifyBuckled(ent.Owner, args.Strap.Owner);
        UpdateBuckledDepth(ent.Owner, args.Strap.Owner);
    }

    /// <summary>
    /// Updates depth when the buckled state arrives from the server without local prediction.
    /// </summary>
    private void OnBuckleState(Entity<BuckleComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        if (ent.Comp.BuckledTo is not { } strap)
        {
            _bedsheetCover.NotifyUnbuckled(ent.Owner);
            RestoreBuckledDepth((ent.Owner, ent.Comp));
            return;
        }

        _bedsheetCover.NotifyBuckled(ent.Owner, strap);
        UpdateBuckledDepth(ent.Owner, strap);
    }

    /// <summary>
    /// Recomputes the draw depth of a buckled entity, e.g. when a bedsheet is placed or removed.
    /// </summary>
    public void RefreshBuckledDepth(EntityUid buckledEntity)
    {
        if (!TryComp<BuckleComponent>(buckledEntity, out var buckle) || buckle.BuckledTo is not { } strap)
            return;

        UpdateBuckledDepth(buckledEntity, strap);
    }

    private void UpdateBuckledDepth(EntityUid buckledEntity, EntityUid strapUid)
    {
        if (!TryComp<BuckleComponent>(buckledEntity, out var buckle))
            return;

        if (!TryComp<SpriteComponent>(strapUid, out var strapSprite))
            return;

        if (!TryComp<SpriteComponent>(buckledEntity, out var buckledSprite))
            return;

        var angle = _xformSystem.GetWorldRotation(strapUid) + _eye.CurrentEye.Rotation; // Get true screen position, or close enough

        var lower = angle.GetCardinalDir() == Direction.North;
        var targetDepth = strapSprite.DrawDepth - 1;

        if (_bedsheetCover.TryGetSheetDepth(strapUid, out var sheetDepth))
        {
            lower = true;
            targetDepth = Math.Min(targetDepth, sheetDepth - 1);
        }

        if (lower)
        {
            // This will only assign if empty, it won't get overwritten by new depth on multiple calls, which do happen easily
            buckle.OriginalDrawDepth ??= buckledSprite.DrawDepth;
            if (buckledSprite.DrawDepth != targetDepth)
                _sprite.SetDrawDepth((buckledEntity, buckledSprite), targetDepth);
        }
        else if (buckle.OriginalDrawDepth.HasValue)
        {
            _sprite.SetDrawDepth((buckledEntity, buckledSprite), buckle.OriginalDrawDepth.Value);
            buckle.OriginalDrawDepth = null;
        }
    }

    /// <summary>
    /// Was the draw depth of the buckled entity lowered? Reset it upon unbuckling.
    /// </summary>
    private void OnUnbuckledEvent(Entity<BuckleComponent> ent, ref UnbuckledEvent args)
    {
        _bedsheetCover.NotifyUnbuckled(ent.Owner);
        RestoreBuckledDepth((ent.Owner, ent.Comp));
    }

    private void RestoreBuckledDepth(Entity<BuckleComponent> ent)
    {
        if (!TryComp<SpriteComponent>(ent.Owner, out var buckledSprite))
            return;

        if (!ent.Comp.OriginalDrawDepth.HasValue)
            return;

        _sprite.SetDrawDepth((ent.Owner, buckledSprite), ent.Comp.OriginalDrawDepth.Value);
        ent.Comp.OriginalDrawDepth = null;
    }

    private void OnAppearanceChange(EntityUid uid, BuckleComponent component, ref AppearanceChangeEvent args)
    {
        if (!TryComp<RotationVisualsComponent>(uid, out var rotVisuals))
            return;

        if (!Appearance.TryGetData<bool>(uid, BuckleVisuals.Buckled, out var buckled, args.Component) ||
            !buckled ||
            args.Sprite == null)
        {
            _rotationVisualizerSystem.SetHorizontalAngle((uid, rotVisuals), rotVisuals.DefaultRotation);
            return;
        }

        // Animate strapping yourself to something at a given angle
        // TODO: Dump this when buckle is better
        _rotationVisualizerSystem.AnimateSpriteRotation(uid, args.Sprite, rotVisuals.HorizontalRotation, 0.125f);
    }
}

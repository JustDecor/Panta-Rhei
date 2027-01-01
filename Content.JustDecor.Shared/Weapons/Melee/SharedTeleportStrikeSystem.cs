using System.Linq;
using System.Numerics;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Events;
using Content.Shared.Movement.Events;
using Content.Shared.Movement.Systems;
using Content.Shared.Physics;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Events;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.JustDecor.Shared.Weapons.Melee;

/// <summary>
/// Handles the teleport strike: when a melee attack lands from a distance, the attacker
/// teleports behind the target, strikes and returns to the original position.
/// </summary>
public sealed class SharedTeleportStrikeSystem : EntitySystem
{
    /// <summary>
    /// Delay before performing the attack after teleporting.
    /// </summary>
    private const float AttackDelay = 0.1f;

    /// <summary>
    /// Additional delay added to return time after attack.
    /// </summary>
    private const float ExtraReturnDelay = 0.2f;

    /// <summary>
    /// Minimum distance to the target before the teleport strike kicks in.
    /// </summary>
    private const float MinTeleportDistance = 1.5f;

    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;
    [Dependency] private readonly SharedMeleeWeaponSystem _melee = default!;
    [Dependency] private readonly MovementSpeedModifierSystem _movementSpeed = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly INetManager _net = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TeleportStrikeComponent, MeleeHitEvent>(OnMeleeHit);
        SubscribeLocalEvent<TeleportStrikeLockComponent, RefreshMovementSpeedModifiersEvent>(OnRefreshMovespeed);
        SubscribeLocalEvent<TeleportStrikeLockComponent, ChangeDirectionAttemptEvent>(OnChangeDirection);
    }

    private void OnMeleeHit(Entity<TeleportStrikeComponent> ent, ref MeleeHitEvent args)
    {
        if (_net.IsClient || !args.IsHit || args.HitEntities.Count == 0)
            return;

        var user = args.User;
        var target = args.HitEntities.First();

        if (target == user
            || HasComp<TeleportStrikeLockComponent>(user)
            || !TryComp<MeleeWeaponComponent>(ent.Owner, out var melee)
            || melee.NextAttack > _timing.CurTime)
            return;

        var userXform = Transform(user);
        var targetXform = Transform(target);
        if (userXform.MapID != targetXform.MapID)
            return;

        var userPos = _xform.GetWorldPosition(userXform);
        var targetPos = _xform.GetWorldPosition(targetXform);
        var offset = targetPos - userPos;
        var distance = offset.Length();

        if (distance <= MinTeleportDistance || distance > ent.Comp.MaxRange)
            return;

        var ev = new TeleportAttemptEvent(false);
        RaiseLocalEvent(user, ref ev);
        if (ev.Cancelled)
            return;

        var direction = offset / distance;
        var ray = new CollisionRay(
            userPos,
            direction,
            (int) (CollisionGroup.Impassable | CollisionGroup.InteractImpassable));

        var hit = _physics.IntersectRay(userXform.MapID, ray, distance, user).FirstOrNull();
        if (hit != null && hit.Value.HitEntity != target)
            return;

        var originalCoords = userXform.Coordinates;
        var originalVelocity = Vector2.Zero;
        if (TryComp<PhysicsComponent>(user, out var physics))
        {
            originalVelocity = physics.LinearVelocity;
            _physics.SetLinearVelocity(user, Vector2.Zero, body: physics);
        }

        var lockComp = EnsureComp<TeleportStrikeLockComponent>(user);
        lockComp.ReturnCoordinates = originalCoords;
        lockComp.ReturnVelocity = originalVelocity;
        lockComp.Target = target;
        lockComp.Weapon = ent.Owner;
        lockComp.AttackTime = _timing.CurTime + TimeSpan.FromSeconds(AttackDelay);
        lockComp.ReturnTime = _timing.CurTime + TimeSpan.FromSeconds(ent.Comp.ReturnDelay + ExtraReturnDelay);
        Dirty(user, lockComp);

        _movementSpeed.RefreshMovementSpeedModifiers(user);

        if (ent.Comp.TeleportSound is { } sound)
            _audio.PlayPredicted(sound, user, user);

        var behindPos = targetPos + direction * ent.Comp.BehindOffset;
        _xform.SetWorldPosition(user, behindPos);

        var directionToTarget = targetPos - behindPos;
        if (directionToTarget.LengthSquared() > 0.01f)
            _xform.SetWorldRotation(user, Angle.FromWorldVec(directionToTarget));

        // Cancel the original hit; the delayed attack is performed from behind the target.
        args.Handled = true;
    }

    private void OnRefreshMovespeed(Entity<TeleportStrikeLockComponent> ent, ref RefreshMovementSpeedModifiersEvent args)
    {
        args.ModifySpeed(0f, 0f);
    }

    private void OnChangeDirection(Entity<TeleportStrikeLockComponent> ent, ref ChangeDirectionAttemptEvent args)
    {
        args.Cancel();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_net.IsClient)
            return;

        var query = EntityQueryEnumerator<TeleportStrikeLockComponent>();
        while (query.MoveNext(out var uid, out var lockComp))
        {
            if (lockComp.AttackTime != TimeSpan.Zero && _timing.CurTime >= lockComp.AttackTime)
            {
                lockComp.AttackTime = TimeSpan.Zero;
                Dirty(uid, lockComp);

                if (Exists(lockComp.Target)
                    && !TerminatingOrDeleted(lockComp.Weapon)
                    && TryComp<MeleeWeaponComponent>(lockComp.Weapon, out var melee))
                {
                    melee.NextAttack = _timing.CurTime;
                    _melee.AttemptLightAttack(uid, lockComp.Weapon, melee, lockComp.Target);
                }
            }

            if (_timing.CurTime < lockComp.ReturnTime)
                continue;

            _xform.SetCoordinates(uid, lockComp.ReturnCoordinates);

            if (TryComp<PhysicsComponent>(uid, out var physics))
                _physics.SetLinearVelocity(uid, lockComp.ReturnVelocity, body: physics);

            RemComp<TeleportStrikeLockComponent>(uid);
            _movementSpeed.RefreshMovementSpeedModifiers(uid);
        }
    }
}

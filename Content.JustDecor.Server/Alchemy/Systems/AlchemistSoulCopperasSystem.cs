using Content.JustDecor.Shared.Alchemy.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Inventory;
using Robust.Shared.Containers;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Alchemy.Systems;

/// <summary>
/// Slowly ruins worn gear and spills bag contents before destroying it.
/// </summary>
public sealed class AlchemistSoulCopperasSystem : EntitySystem
{
    private const SlotFlags CorrodedSlots =
        SlotFlags.HEAD |
        SlotFlags.EYES |
        SlotFlags.EARS |
        SlotFlags.MASK |
        SlotFlags.OUTERCLOTHING |
        SlotFlags.INNERCLOTHING |
        SlotFlags.NECK |
        SlotFlags.BACK |
        SlotFlags.BELT |
        SlotFlags.GLOVES |
        SlotFlags.LEGS |
        SlotFlags.FEET |
        SlotFlags.SUITSTORAGE;

    [Dependency] private readonly DamageableSystem _damageable = default!;
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly InventorySystem _inventory = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    private readonly Dictionary<EntityUid, CorrosionState> _corrosion = [];

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<EntityTerminatingEvent>(OnTerminating);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<AlchemistSoulCopperasComponent, InventoryComponent>();
        while (query.MoveNext(out var uid, out var comp, out var inventory))
        {
            if (_timing.CurTime < comp.NextUpdate)
                continue;

            comp.NextUpdate = _timing.CurTime + TimeSpan.FromSeconds(comp.Interval);

            var candidates = new List<EntityUid>();
            var enumerator = _inventory.GetSlotEnumerator((uid, inventory), CorrodedSlots);
            while (enumerator.NextItem(out var item))
            {
                if (!TerminatingOrDeleted(item))
                    candidates.Add(item);
            }

            if (candidates.Count == 0)
                continue;

            var target = _random.Pick(candidates);
            if (HasComp<DamageableComponent>(target))
            {
                var damage = new DamageSpecifier
                {
                    DamageDict =
                    {
                        ["Caustic"] = FixedPoint2.New(comp.DamagePerTick),
                        ["Heat"] = FixedPoint2.New(comp.DamagePerTick * 0.5f),
                    },
                };
                _damageable.TryChangeDamage(target, damage, true, origin: uid);
                continue;
            }

            if (!TryGetTrackedEquipLocation(target, out var equippedOwner, out var equippedSlot))
            {
                _corrosion.Remove(target);
                continue;
            }

            if (_corrosion.TryGetValue(target, out var corrosion)
                && (corrosion.EquippedOwner != equippedOwner || corrosion.SlotName != equippedSlot))
            {
                corrosion = default;
            }

            corrosion = new CorrosionState(corrosion.Amount + comp.DamagePerTick, equippedOwner, equippedSlot);
            _corrosion[target] = corrosion;

            if (corrosion.Amount >= comp.CorrodeThreshold)
            {
                _corrosion.Remove(target);
                SpillContainedItems(target);
                QueueDel(target);
            }
        }
    }

    private void OnTerminating(ref EntityTerminatingEvent args)
    {
        _corrosion.Remove(args.Entity);
    }

    private void SpillContainedItems(EntityUid uid)
    {
        if (!TryComp<ContainerManagerComponent>(uid, out var containerManager))
            return;

        var coordinates = Transform(uid).Coordinates;
        foreach (var container in _container.GetAllContainers(uid, containerManager))
        {
            _container.EmptyContainer(container, true, coordinates);
        }
    }

    private bool TryGetTrackedEquipLocation(EntityUid item, out EntityUid owner, out string slotName)
    {
        owner = EntityUid.Invalid;
        slotName = string.Empty;

        if (!_container.TryGetContainingContainer(item, out var container)
            || !_inventory.TryGetSlot(container.Owner, container.ID, out var slot)
            || (slot.SlotFlags & CorrodedSlots) == 0)
            return false;

        owner = container.Owner;
        slotName = slot.Name;
        return true;
    }

    private readonly record struct CorrosionState(float Amount, EntityUid EquippedOwner, string SlotName);
}

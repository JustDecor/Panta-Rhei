using Content.JustDecor.Server.Alchemy.Components;
using Content.JustDecor.Shared.Alchemy.EntityEffects;
using Content.JustDecor.Shared.Witch;
using Content.JustDecor.Shared.Witch.EntityEffects;
using Content.Server.Body.Systems;
using Content.Server.Stack;
using Content.Shared.Body.Components;
using Content.Shared.Chemistry;
using Content.Shared.Chemistry.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.EntityEffects;
using Content.Shared.FixedPoint;
using Content.Shared.Humanoid;
using Content.Shared.Maps;
using Content.Shared.Mobs.Components;
using Content.Shared.Stacks;
using Content.Shared.StatusEffectNew;
using Content.Shared.Tag;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.JustDecor.Server.Alchemy.Systems;

/// <summary>
/// Runs the JustDecor alchemy and witchcraft reagent effects that need server logic.
/// </summary>
public sealed class JustDecorEntityEffectSystem : EntitySystem
{
    private static readonly TimeSpan StructureAcidDuration = TimeSpan.FromSeconds(8);

    private static readonly Dictionary<string, PhilosopherStoneStackTransmutation> PhilosopherStoneTransmutations = new()
    {
        { "Steel", new("SheetGlass", 1) },
        { "Brass", new("SheetRGlass", 2) },
        { "Plasteel", new("SheetPGlass", 2) },
        { "Glass", new("MaterialDiamond", 5) },
        { "ReinforcedGlass", new("SheetPGlass", 2) },
        { "Plasma", new("IngotGold", 3) },
        { "PlasmaGlass", new("SheetUGlass", 2) },
        { "ReinforcedPlasmaGlass", new("SheetRUGlass", 2) },
        { "Uranium", new("IngotSilver", 2) },
        { "Silver", new("IngotGold", 2) },
        { "Gold", new("MaterialDiamond", 2) },
        { "MetalRod", new("SheetBrass", 2) },
        { "Cloth", new("MaterialDurathread", 2) },
        { "WoodPlank", new("MaterialCloth", 2) },
        { "Paper", new("SpaceCash", 1, 10) },
        { "Plastic", new("SpaceCashCounterfeit", 1, 10) },
        { "Cardboard", new("SheetPaper", 2) },
        { "Bananium", new("IngotGold", 2) },
        { "GoldOre", new("SilverOre1", 2) },
        { "SilverOre", new("GoldOre1", 2) },
        { "PlasmaOre", new("GoldOre1", 2) },
        { "UraniumOre", new("SilverOre1", 2) },
        { "DiamondOre", new("MaterialDiamond", 1) },
    };

    private static readonly Dictionary<string, string> PhilosopherStoneWallTransmutations = new()
    {
        { "WallSolid", "WallSilver" },
        { "WallSilver", "WallGold" },
        { "WallGold", "WallUranium" },
        { "WallWood", "WallSolid" },
        { "WallReinforced", "WallPlastitanium" },
    };

    private static readonly Dictionary<string, string> PhilosopherStoneFloorTransmutations = new()
    {
        { "Plating", "FloorDarkMarble" },
        { "FloorSteel", "FloorGold" },
        { "FloorWhite", "FloorGlass" },
        { "FloorWood", "FloorDark" },
        { "FloorDark", "FloorRGlass" },
        { "FloorTechMaint", "FloorClown" },
        { "FloorTechMaintDark", "FloorDarkMarble" },
        { "FloorMono", "FloorRGlass" },
    };

    private static readonly string[] MagicalReagents =
    [
        "WitchLove",
        "WitchParanoia",
        "WitchRage",
        "WitchInvisibility",
        "WitchMindFog",
        "WitchMirrorCurse",
        "WitchBloodBond",
        "WitchSoulShadow",
        "WitchSubstitution",
        "WitchBlackBile",
        "WitchEcho",
        "WitchNameCurse",
        "WitchHungerPotion",
        "InteractionChaosMixture",
    ];

    [Dependency] private readonly BloodstreamSystem _bloodstream = default!;
    [Dependency] private readonly DamageableSystem _damageable = default!;
    [Dependency] private readonly IPrototypeManager _prototype = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly SharedSolutionContainerSystem _solutions = default!;
    [Dependency] private readonly StackSystem _stack = default!;
    [Dependency] private readonly StatusEffectsSystem _statusEffects = default!;
    [Dependency] private readonly TagSystem _tags = default!;
    [Dependency] private readonly TileSystem _tileSystem = default!;
    [Dependency] private readonly TurfSystem _turf = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TransformComponent, EntityEffectEvent<CleanseWitchEffects>>(OnExecuteCleanseWitchEffects);
        SubscribeLocalEvent<TransformComponent, EntityEffectEvent<JustDecorAcidCorrode>>(OnExecuteAcidCorrode);
        SubscribeLocalEvent<TransformComponent, EntityEffectEvent<PhilosopherStoneEffect>>(OnExecutePhilosopherStone);
        SubscribeLocalEvent<TransformComponent, EntityEffectEvent<ChaosMixtureEffect>>(OnExecuteChaosMixture);
    }

    private void OnExecuteCleanseWitchEffects(Entity<TransformComponent> ent, ref EntityEffectEvent<CleanseWitchEffects> args)
    {
        var target = ent.Owner;

        foreach (var effect in WitchStatusEffectIds.WitchEffects)
        {
            _statusEffects.TryRemoveStatusEffect(target, effect);
        }

        if (!TryComp<BloodstreamComponent>(target, out var bloodstream)
            || !_solutions.ResolveSolution(target, bloodstream.BloodSolutionName, ref bloodstream.BloodSolution, out var chemSolution))
            return;

        foreach (var magicalReagent in MagicalReagents)
        {
            var reagentId = new ReagentId(magicalReagent, null);
            var quantity = chemSolution.GetReagentQuantity(reagentId);
            if (quantity > FixedPoint2.Zero)
                _solutions.RemoveReagent(bloodstream.BloodSolution.Value, reagentId, quantity);
        }
    }

    private void OnExecuteAcidCorrode(Entity<TransformComponent> ent, ref EntityEffectEvent<JustDecorAcidCorrode> args)
    {
        TryApplyDirectAcid(ent.Owner, args.Effect.CausticDamage * args.Scale);
    }

    private void OnExecutePhilosopherStone(Entity<TransformComponent> ent, ref EntityEffectEvent<PhilosopherStoneEffect> args)
    {
        if (TryApplyDirectPhilosopherStone(ent.Owner))
            return;

        TryApplyPhilosopherStoneSpeciesShift(ent.Owner, args.Scale, args.Effect);
    }

    private void OnExecuteChaosMixture(Entity<TransformComponent> ent, ref EntityEffectEvent<ChaosMixtureEffect> args)
    {
        if (args.Effect.Reagents.Count == 0)
            return;

        if (!TryComp<BloodstreamComponent>(ent.Owner, out var bloodstream))
            return;

        var reagent = _random.Pick(args.Effect.Reagents);
        var solution = new Solution(reagent.Id, FixedPoint2.New(args.Effect.Quantity));
        _bloodstream.TryAddToBloodstream((ent.Owner, bloodstream), solution);
    }

    public bool TryApplyDirectAcid(EntityUid target, float amount)
    {
        if (IsStructure(target))
        {
            var structureDamage = CreateStructureAcidDamage(amount);
            var now = _timing.CurTime;

            if (TryComp<AcidCorrodingComponent>(target, out var existing))
            {
                existing.ExpiresAt = now + StructureAcidDuration;
                existing.DamagePerSecond = structureDamage;
                Dirty(target, existing);
                return true;
            }

            AddComp(target, new AcidCorrodingComponent
            {
                ExpiresAt = now + StructureAcidDuration,
                NextDamageAt = now + TimeSpan.FromSeconds(1),
                DamagePerSecond = structureDamage,
            });

            return true;
        }

        if (!TryComp(target, out DamageableComponent? damageable))
            return false;

        var damage = new DamageSpecifier(_prototype.Index<DamageTypePrototype>("Caustic"), FixedPoint2.New(amount));
        _damageable.TryChangeDamage((target, damageable), damage, true, origin: target);
        return true;
    }

    public bool TryApplyDirectPhilosopherStone(EntityUid target)
    {
        if (!TryComp(target, out StackComponent? stack))
            return false;

        if (!PhilosopherStoneTransmutations.TryGetValue(stack.StackTypeId, out var transmutation))
            return false;

        var outputCount = (stack.Count / transmutation.InputRatio) * transmutation.OutputMultiplier;
        if (outputCount <= 0)
            return TryApplyPhilosopherStoneWallTransmutation(target);

        var batches = outputCount / transmutation.OutputMultiplier;
        var consumedCount = batches * transmutation.InputRatio;
        var remainingCount = stack.Count - consumedCount;

        var coords = Transform(target).Coordinates;
        var replacement = Spawn(transmutation.OutputPrototype, coords);
        if (TryComp(replacement, out StackComponent? replacementStack))
            _stack.SetCount(replacement, outputCount, replacementStack);

        if (remainingCount > 0)
            _stack.SetCount(target, remainingCount, stack);
        else
            QueueDel(target);

        return true;
    }

    public bool TryApplyPhilosopherStoneTileTransmutation(TileRef tile)
    {
        var currentTile = _turf.GetContentTileDefinition(tile).ID;
        if (!PhilosopherStoneFloorTransmutations.TryGetValue(currentTile, out var replacementId))
            return false;

        var replacement = _prototype.Index<ContentTileDefinition>(replacementId);
        return _tileSystem.ReplaceTile(tile, replacement);
    }

    private bool TryApplyPhilosopherStoneWallTransmutation(EntityUid target)
    {
        var prototypeId = MetaData(target).EntityPrototype?.ID;
        if (prototypeId == null || !PhilosopherStoneWallTransmutations.TryGetValue(prototypeId, out var replacementId))
            return false;

        var xform = Transform(target);
        var replacement = Spawn(replacementId, xform.Coordinates);
        Transform(replacement).LocalRotation = xform.LocalRotation;
        QueueDel(target);
        return true;
    }

    private bool IsStructure(EntityUid target)
    {
        if (_tags.HasTag(target, "Structure") || _tags.HasTag(target, "Wall"))
            return true;

        return Transform(target).Anchored &&
               HasComp<DamageableComponent>(target) &&
               !HasComp<MobStateComponent>(target);
    }

    private DamageSpecifier CreateStructureAcidDamage(float amount)
    {
        return new DamageSpecifier
        {
            DamageDict =
            {
                [_prototype.Index<DamageTypePrototype>("Structural").ID] = FixedPoint2.New(amount * 1.5f),
                [_prototype.Index<DamageTypePrototype>("Heat").ID] = FixedPoint2.New(amount),
            },
        };
    }

    private bool TryApplyPhilosopherStoneSpeciesShift(EntityUid target, float metabolizedQuantity, PhilosopherStoneEffect effect)
    {
        if (!HasComp<HumanoidProfileComponent>(target))
            return false;

        if (!TryComp<BloodstreamComponent>(target, out var bloodstream)
            || !_solutions.ResolveSolution(target, bloodstream.BloodSolutionName, ref bloodstream.BloodSolution, out var chemSolution))
            return false;

        var reagentId = new ReagentId(effect.Reagent, null);
        var quantity = chemSolution.GetReagentQuantity(reagentId).Float();
        var memory = EnsureComp<PhilosopherStoneSpeciesMemoryComponent>(target);

        if (quantity < 1f)
        {
            memory.TriggerReady = true;
            memory.AccumulatedIntake = 0f;
        }

        if (quantity > 0f && memory.TriggerReady)
            memory.AccumulatedIntake += metabolizedQuantity;

        if (!memory.TriggerReady || memory.AccumulatedIntake < effect.SpeciesShiftThreshold)
            return false;

        memory.TriggerReady = false;
        memory.AccumulatedIntake = 0f;
        memory.PendingShift = true;
        return true;
    }

    private readonly record struct PhilosopherStoneStackTransmutation(string OutputPrototype, int InputRatio, int OutputMultiplier = 1);
}

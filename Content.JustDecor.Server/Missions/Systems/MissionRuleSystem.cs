using System.Numerics;
using Content.JustDecor.Shared.Missions.Components;
using Content.Server.GameTicking;
using Content.Server.GameTicking.Rules;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Random;

namespace Content.JustDecor.Server.Missions.Systems;

public sealed class MissionRuleSystem : GameRuleSystem<MissionRuleComponent>
{
    [Dependency] private readonly GameTicker _ticker = default!;
    [Dependency] private readonly IRobustRandom _random = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MissionSpawnerComponent, MapInitEvent>(OnSpawnerMapInit);
    }

    protected override void Started(EntityUid uid, MissionRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);
        SpawnForRule(args.RuleId);
    }

    private void OnSpawnerMapInit(EntityUid uid, MissionSpawnerComponent component, MapInitEvent args)
    {
        TrySpawnForMapInit(uid, component);
    }

    private void SpawnForRule(string ruleId)
    {
        var query = EntityQueryEnumerator<MissionSpawnerComponent>();
        while (query.MoveNext(out var uid, out var spawner))
        {
            if (spawner.Spawned || !spawner.GameRules.Contains(ruleId))
                continue;

            SpawnMission(uid, spawner);
        }
    }

    private void TrySpawnForMapInit(EntityUid uid, MissionSpawnerComponent component)
    {
        if (component.Spawned)
            return;

        if (component.GameRules.Count == 0)
        {
            SpawnMission(uid, component);
            return;
        }

        foreach (var rule in component.GameRules)
        {
            if (_ticker.IsGameRuleActive(rule))
            {
                SpawnMission(uid, component);
                return;
            }
        }
    }

    private void SpawnMission(EntityUid uid, MissionSpawnerComponent component)
    {
        if (component.Chance != 1.0f && !_random.Prob(component.Chance))
            return;

        if (component.Prototypes.Count == 0)
        {
            Log.Warning($"Prototype list in MissionSpawnerComponent is empty! Entity: {ToPrettyString(uid)}");
            return;
        }

        var coords = Transform(uid).Coordinates;
        if (component.SpawnAll)
        {
            foreach (var proto in component.Prototypes)
                Spawn(proto, coords.Offset(RandomOffset(component.Offset)));
        }
        else
        {
            Spawn(_random.Pick(component.Prototypes), coords.Offset(RandomOffset(component.Offset)));
        }

        component.Spawned = true;

        if (component.DeleteAfterSpawn && !TerminatingOrDeleted(uid))
            QueueDel(uid);
    }

    private Vector2 RandomOffset(float offset)
    {
        if (offset <= 0f)
            return Vector2.Zero;

        return new Vector2(
            _random.NextFloat(-offset, offset),
            _random.NextFloat(-offset, offset));
    }
}

using Content.JustDecor.Server.Interaction.Components;
using Content.Server.Popups;
using Content.Server.Station.Systems;
using Content.Server.Storage.EntitySystems;
using Content.Shared.Interaction.Events;

namespace Content.JustDecor.Server.Interaction.Systems;

public sealed partial class UseOnStationOnlySystem : EntitySystem
{
    [Dependency] private readonly StationSystem _station = default!;
    [Dependency] private readonly PopupSystem _popup = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<UseOnStationOnlyComponent, UseInHandEvent>(OnUse, before: [typeof(SpawnItemsOnUseSystem)]);
    }

    private void OnUse(Entity<UseOnStationOnlyComponent> item, ref UseInHandEvent args)
    {
        if (_station.GetOwningStation(args.User) is not null)
            return;

        _popup.PopupEntity(Loc.GetString("use-on-station-only-not-on-station"), args.User, args.User);
        args.Handled = true;
    }
}

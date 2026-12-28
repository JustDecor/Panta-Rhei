using System;
using System.Numerics;
using Content.Client.UserInterface.Controls;
using Content.JustDecor.Shared.Brewing;
using Content.Shared.Chemistry.Reagent;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.CustomControls;
using Robust.Shared.Prototypes;
using static Robust.Client.UserInterface.Controls.BoxContainer;

namespace Content.JustDecor.Client.Brewing.UI;

public sealed class BrewStationWindow : DefaultWindow
{
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;

    private readonly RichTextLabel _voiceHintLabel;
    private readonly Button _startButton;
    private readonly SpriteView _containerSprite;
    private readonly Label _containerNameLabel;
    private readonly Label _volumeLabel;
    private readonly BoxContainer _reagentList;

    public event Action? StartPressed;

    public BrewStationWindow()
    {
        IoCManager.InjectDependencies(this);
        MinSize = SetSize = new Vector2(420, 420);
        Title = Loc.GetString("brew-station-ui-title");

        var root = new BoxContainer
        {
            Orientation = LayoutOrientation.Vertical,
            SeparationOverride = 6,
        };

        _voiceHintLabel = new RichTextLabel();
        _startButton = new Button();
        _startButton.OnPressed += _ => StartPressed?.Invoke();

        _containerSprite = new SpriteView
        {
            SetSize = new Vector2(96, 96),
            Scale = new Vector2(3, 3),
        };

        _containerNameLabel = new Label();
        _volumeLabel = new Label();
        _reagentList = new BoxContainer
        {
            Orientation = LayoutOrientation.Vertical,
            SeparationOverride = 2,
        };

        root.AddChild(_voiceHintLabel);
        root.AddChild(_startButton);
        root.AddChild(_containerSprite);
        root.AddChild(_containerNameLabel);
        root.AddChild(_volumeLabel);

        var reagentScroll = new ScrollContainer
        {
            VerticalExpand = true,
        };
        reagentScroll.AddChild(_reagentList);

        var reagentPanel = new PanelContainer();
        reagentPanel.AddChild(reagentScroll);
        root.AddChild(reagentPanel);

        Contents.AddChild(root);
        UpdateState(new BrewStationBoundUserInterfaceState(
            Loc.GetString("brew-station-ui-title"),
            string.Empty,
            null,
            null,
            null,
            null,
            null,
            false));
    }

    public void UpdateState(BrewStationBoundUserInterfaceState state)
    {
        Title = state.Title;
        _voiceHintLabel.SetMessage(Loc.GetString("brew-station-ui-voice", ("commands", state.VoiceHint)));
        _startButton.Text = state.Mixing
            ? Loc.GetString("brew-station-ui-mixing")
            : Loc.GetString("brew-station-ui-start");
        _startButton.Disabled = state.Mixing;

        if (state.Container is { } container)
        {
            _containerSprite.SetEntity(container);
            _containerSprite.Visible = true;
        }
        else
        {
            _containerSprite.SetEntity(null);
            _containerSprite.Visible = false;
        }

        _containerNameLabel.Text = state.ContainerName ?? Loc.GetString("brew-station-ui-empty");
        _volumeLabel.Text = state.Volume != null && state.MaxVolume != null
            ? Loc.GetString("brew-station-ui-volume", ("current", state.Volume), ("max", state.MaxVolume))
            : string.Empty;

        _reagentList.RemoveAllChildren();
        if (state.Reagents is not { Count: > 0 })
        {
            _reagentList.AddChild(new Label { Text = Loc.GetString("brew-station-ui-no-reagents") });
            return;
        }

        foreach (var (reagent, quantity) in state.Reagents)
        {
            var reagentName = reagent.Prototype;
            if (_prototypeManager.TryIndex<ReagentPrototype>(reagent.Prototype, out var proto))
                reagentName = proto.LocalizedName;

            _reagentList.AddChild(new Label
            {
                Text = Loc.GetString("brew-station-ui-reagent", ("reagent", reagentName), ("amount", quantity)),
            });
        }
    }
}

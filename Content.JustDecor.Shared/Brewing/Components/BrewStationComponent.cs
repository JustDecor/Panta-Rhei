using Content.Shared.Chat;
using Content.Shared.Speech.Components;

namespace Content.JustDecor.Shared.Brewing.Components;

[RegisterComponent]
public sealed partial class BrewStationComponent : Component
{
    [DataField(required: true)]
    public List<string> VoiceCommands = [];

    [DataField]
    public float ListenRange = SharedChatSystem.VoiceRange;

    /// <summary>
    /// Shown in the UI so players know what to say near the station.
    /// </summary>
    [DataField]
    public string VoiceHint = string.Empty;

    [ViewVariables]
    public bool LastMixingState;
}

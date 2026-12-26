using Robust.Shared.GameStates;

namespace Content.JustDecor.Shared.MartialArts.Core;

/// <summary>
/// Tracks which martial art an entity currently knows.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class MartialArtsKnowledgeComponent : Component
{
    [DataField, AutoNetworkedField]
    public MartialArtsForms MartialArtsForm = MartialArtsForms.CloseQuartersCombat;

    [DataField, AutoNetworkedField]
    public bool Blocked;
}

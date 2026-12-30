using Content.JustDecor.Shared.Visuals;
using Robust.Shared.GameStates;

namespace Content.JustDecor.Shared.Visuals.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class JustDecorClientTextureVisionComponent : Component
{
    [DataField, AutoNetworkedField]
    public JustDecorClientTextureVisionMode Mode = JustDecorClientTextureVisionMode.Xeno;

    [DataField, AutoNetworkedField]
    public float Range = 10f;
}

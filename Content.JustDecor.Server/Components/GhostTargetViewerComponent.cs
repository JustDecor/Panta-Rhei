// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.JustDecor.Server.Components;

[RegisterComponent]
public sealed partial class GhostTargetViewerComponent : Component
{
    public readonly HashSet<EntityUid> Spirits = new();
    public bool HadLayer;
}

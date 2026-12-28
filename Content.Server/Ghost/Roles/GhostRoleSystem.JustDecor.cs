using Content.Server.Ghost.Roles.Components;

namespace Content.Server.Ghost.Roles;

public sealed partial class GhostRoleSystem
{
    public void SetTaken(GhostRoleComponent role, bool taken)
    {
        role.Taken = taken;
    }
}

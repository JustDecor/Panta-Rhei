using Robust.Shared.ContentPack;

namespace Content.JustDecor.Server.Entry;

/// <summary>
/// Entry point for the JustDecor server content assembly.
/// </summary>
public sealed class EntryPoint : GameServer
{
    public override void PreInit()
    {
        Dependencies.InjectDependencies(this);
    }
}

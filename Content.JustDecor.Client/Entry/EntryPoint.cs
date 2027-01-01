using Robust.Shared.ContentPack;

namespace Content.JustDecor.Client.Entry;

/// <summary>
/// Entry point for the JustDecor client content assembly.
/// </summary>
public sealed class EntryPoint : GameClient
{
    public override void PreInit()
    {
        Dependencies.InjectDependencies(this);
    }
}

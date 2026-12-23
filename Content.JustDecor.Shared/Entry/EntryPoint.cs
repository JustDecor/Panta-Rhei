using Robust.Shared.ContentPack;

namespace Content.JustDecor.Shared.Entry;

/// <summary>
/// Entry point for the JustDecor shared content assembly.
/// </summary>
public sealed class EntryPoint : GameShared
{
    public override void PreInit()
    {
        Dependencies.InjectDependencies(this);
    }
}

namespace Content.Shared.Preferences;

/// <summary>
/// Raised before a character profile name is saved.
/// A listener can mark the name as invalid and set a Fluent reason key.
/// </summary>
public sealed class ProfileNameValidationEvent : EntityEventArgs
{
    public string Name { get; }

    public bool IsValid { get; set; } = true;

    public string? ReasonKey { get; set; }

    public ProfileNameValidationEvent(string name)
    {
        Name = name;
    }
}

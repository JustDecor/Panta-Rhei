using Content.Shared.Preferences;

namespace Content.JustDecor.Shared.Preferences;

/// <summary>
/// Applies the Ukrainian name rules to character profile names.
/// </summary>
public sealed class UkrainianNameValidationSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ProfileNameValidationEvent>(OnValidateName);
    }

    private void OnValidateName(ProfileNameValidationEvent ev)
    {
        if (!UkrainianNameValidator.IsValidName(ev.Name, out var reasonKey))
        {
            ev.IsValid = false;
            ev.ReasonKey = reasonKey;
        }
    }
}

namespace Content.JustDecor.Shared.Weapons.Melee;

/// <summary>
/// Raised when an entity attempts to teleport. Can be cancelled by other systems.
/// </summary>
[ByRefEvent]
public record struct TeleportAttemptEvent(
    bool Predicted = true,
    string? Message = "teleport-blocked-message",
    bool Cancelled = false);

using Content.JustDecor.Shared.MartialArts.Components;
using Robust.Shared.Prototypes;

namespace Content.JustDecor.Shared.MartialArts.Systems;

/// <summary>
/// Convenience helpers for other systems that want to add or reconfigure <see cref="ComboHelperComponent"/>.
/// </summary>
public sealed class ComboHelperIntegrationSystem : EntitySystem
{
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly ComboHelperSystem _comboSystem = default!;

    public bool TryAddComboHelper(EntityUid uid, string? helperPrototypeId = null, bool enabled = true)
    {
        if (helperPrototypeId != null && !_proto.HasIndex<CqcComboHelperPrototype>(helperPrototypeId))
        {
            Log.Warning($"Tried to add ComboHelper with non-existent prototype: {helperPrototypeId}");
            return false;
        }

        var helper = EnsureComp<ComboHelperComponent>(uid);

        if (helperPrototypeId != null)
            _comboSystem.SetHelperPrototype(uid, helperPrototypeId, helper);

        _comboSystem.SetEnabled(uid, enabled, helper);

        Log.Debug(
            helperPrototypeId == null
                ? $"Added dynamic ComboHelper to {uid}"
                : $"Added ComboHelper to {uid} with prototype {helperPrototypeId}");
        return true;
    }

    public void RemoveComboHelper(EntityUid uid)
    {
        if (RemComp<ComboHelperComponent>(uid))
            Log.Debug($"Removed ComboHelper from {uid}");
    }

    public bool TryUpdateHelperPrototype(EntityUid uid, string newPrototypeId, ComboHelperComponent? component = null)
    {
        if (!Resolve(uid, ref component, false))
        {
            Log.Warning($"Tried to update helper prototype on {uid} without ComboHelperComponent");
            return false;
        }

        if (!_proto.HasIndex<CqcComboHelperPrototype>(newPrototypeId))
        {
            Log.Warning($"Tried to update to non-existent prototype: {newPrototypeId}");
            return false;
        }

        _comboSystem.SetHelperPrototype(uid, newPrototypeId, component);
        Log.Debug($"Updated helper prototype for {uid} to {newPrototypeId}");
        return true;
    }

    public bool HasActiveHelper(EntityUid uid, ComboHelperComponent? component = null)
    {
        if (!Resolve(uid, ref component, false))
            return false;

        return component.Enabled;
    }

    public string? GetHelperPrototypeId(EntityUid uid, ComboHelperComponent? component = null)
    {
        if (!Resolve(uid, ref component, false))
            return null;

        return component.Prototype?.Id;
    }
}

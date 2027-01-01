using Content.Server.Administration.Managers;
using Content.Server.Chat.Managers;
using Content.JustDecor.Shared.Preferences;
using Content.Shared.Chat;
using Content.Shared.Database;
using Robust.Server.Player;
using Robust.Shared.Network;
using Robust.Shared.Player;

namespace Content.JustDecor.Server.Chat;

/// <summary>
/// Filters chat messages for banned Ukrainian content.
/// The first violation gives a warning. The next one gives a short temporary ban.
/// </summary>
public sealed class UkrainianChatFilterSystem : EntitySystem
{
    private const int BanDurationMinutes = 5;
    private const int WarningExpirationHours = 24;

    [Dependency] private readonly IPlayerManager _playerManager = default!;
    [Dependency] private readonly IBanManager _banManager = default!;
    [Dependency] private readonly IChatManager _chatManager = default!;
    [Dependency] private readonly ILocalizationManager _loc = default!;

    private readonly Dictionary<NetUserId, WarningState> _warnings = new();

    public enum FilterResult
    {
        Allowed,
        Warned,
        Banned
    }

    private struct WarningState
    {
        public int Count;
        public DateTime LastWarning;
    }

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SpeakMessageAttemptEvent>(OnSpeakAttempt);
    }

    public override void Shutdown()
    {
        base.Shutdown();
        _warnings.Clear();
    }

    private void OnSpeakAttempt(SpeakMessageAttemptEvent ev)
    {
        if (FilterMessage(ev.Sender, ev.Message, out _) != FilterResult.Allowed)
            ev.Cancel();
    }

    /// <summary>
    /// Filters a chat message and applies a warning or a temporary ban when needed.
    /// </summary>
    public FilterResult FilterMessage(EntityUid player, string message, out string? reason)
    {
        reason = null;

        if (!UkrainianNameValidator.ContainsBannedContent(message))
            return FilterResult.Allowed;

        if (!_playerManager.TryGetSessionByEntity(player, out var session))
            return FilterResult.Allowed;

        reason = GetBannedContentReason(message);

        var now = DateTime.UtcNow;
        var userId = session.UserId;

        if (_warnings.TryGetValue(userId, out var state) &&
            (now - state.LastWarning).TotalHours >= WarningExpirationHours)
        {
            state.Count = 0;
        }

        if (state.Count == 0)
        {
            state.Count = 1;
            state.LastWarning = now;
            _warnings[userId] = state;

            IssueWarning(player, session, reason);
            return FilterResult.Warned;
        }

        _warnings.Remove(userId);
        ApplyTemporaryBan(session, reason);
        return FilterResult.Banned;
    }

    private void IssueWarning(EntityUid player, ICommonSession session, string reason)
    {
        var fullMessage = string.Join("\n",
            _loc.GetString("chat-filter-warning"),
            _loc.GetString("chat-filter-warning-reason", ("reason", reason)),
            _loc.GetString("chat-filter-warning-next-is-ban"));

        _chatManager.ChatMessageToOne(
            ChatChannel.Server,
            fullMessage,
            fullMessage,
            player,
            false,
            session.Channel);
    }

    private void ApplyTemporaryBan(ICommonSession session, string reason)
    {
        var banReason = _loc.GetString("chat-filter-temp-ban", ("minutes", BanDurationMinutes));
        var fullReason = $"{banReason} - {reason}";

        var info = new CreateServerBanInfo(fullReason);
        info.AddUser(session.UserId, session.Name);
        info.WithMinutes(BanDurationMinutes);
        info.WithSeverity(NoteSeverity.Minor);

        _banManager.CreateServerBan(info);
    }

    private string GetBannedContentReason(string message)
    {
        if (UkrainianNameValidator.ContainsRussianCharacters(message))
            return _loc.GetString("chat-filter-reason-russian-chars");

        if (UkrainianNameValidator.ContainsBannedCombinations(message))
            return _loc.GetString("chat-filter-reason-banned-combination");

        if (UkrainianNameValidator.TryFindBannedWord(message, out var word))
            return _loc.GetString("chat-filter-reason-banned-word", ("word", word));

        return _loc.GetString("chat-filter-reason-russian-chars");
    }
}

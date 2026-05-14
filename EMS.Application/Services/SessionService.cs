using EMS.DAL.Models;
using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace EMS.Application.Services;

public sealed class SessionService(
    ISessionRepository sessions,
    IEventRepository events,
    ISpeakerRepository speakers,
    IMemoryCache cache) : ISessionService
{
    private static string SessionsPageCacheKey(Guid eventId, int page, int pageSize) =>
        $"sessions:event:{eventId}:{page}:{pageSize}";

    public async Task<SessionDto> AddAsync(CreateSessionRequest request, CancellationToken cancellationToken = default)
    {
        if (await events.GetByIdAsync(request.EventId, cancellationToken) is null)
            throw new NotFoundException("Event not found.");

        var entity = new SessionInfo
        {
            EventId = request.EventId,
            SessionTitle = request.SessionTitle,
            Description = request.Description,
            SessionStart = request.SessionStart,
            SessionEnd = request.SessionEnd,
            SessionUrl = request.SessionUrl
        };

        await sessions.AddAsync(entity, cancellationToken);
        InvalidateSessionCaches(request.EventId);
        cache.Remove(EventServiceCacheKeys.EventDetail(request.EventId));
        return Map(entity, null);
    }

    public async Task<SessionDto> AssignSpeakerAsync(Guid sessionId, AssignSpeakerRequest request, CancellationToken cancellationToken = default)
    {
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken)
            ?? throw new NotFoundException("Session not found.");

        if (await speakers.GetByIdAsync(request.SpeakerId, cancellationToken) is null)
            throw new NotFoundException("Speaker not found.");

        session.SpeakerId = request.SpeakerId;
        await sessions.UpdateAsync(session, cancellationToken);

        var speaker = await speakers.GetByIdAsync(request.SpeakerId, cancellationToken);
        InvalidateSessionCaches(session.EventId);
        cache.Remove(EventServiceCacheKeys.EventDetail(session.EventId));
        return Map(session, speaker?.SpeakerName);
    }

    public async Task<PagedResultDto<SessionDto>> GetByEventPagedAsync(
        Guid eventId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) throw new ArgumentException("Page must be at least 1.", nameof(page));
        if (pageSize < 1 || pageSize > 100) throw new ArgumentException("Page size must be between 1 and 100.", nameof(pageSize));

        if (await events.GetByIdAsync(eventId, cancellationToken) is null)
            throw new NotFoundException("Event not found.");

        var cacheKey = SessionsPageCacheKey(eventId, page, pageSize);
        if (cache.TryGetValue(cacheKey, out PagedResultDto<SessionDto>? cached) && cached is not null)
            return cached;

        var (items, total) = await sessions.GetPagedByEventIdAsync(eventId, page, pageSize, cancellationToken);
        var dto = new PagedResultDto<SessionDto>(
            items.Select(s => Map(s, s.Speaker?.SpeakerName)).ToList(),
            page,
            pageSize,
            total);

        cache.Set(cacheKey, dto, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(45)
        });

        return dto;
    }

    private void InvalidateSessionCaches(Guid eventId)
    {
        for (var p = 1; p <= 20; p++)
        {
            for (var s = 1; s <= 50; s++)
                cache.Remove(SessionsPageCacheKey(eventId, p, s));
        }
    }

    private static SessionDto Map(SessionInfo s, string? speakerName) =>
        new(
            s.SessionId,
            s.EventId,
            s.SessionTitle,
            s.Description,
            s.SessionStart,
            s.SessionEnd,
            s.SessionUrl,
            s.SpeakerId,
            speakerName ?? s.Speaker?.SpeakerName);
}

/// <summary>Shared cache key shape for cross-service invalidation.</summary>
internal static class EventServiceCacheKeys
{
    public static string EventDetail(Guid id) => $"event:detail:{id}";
}

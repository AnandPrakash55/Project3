using EMS.DAL.Models;
using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace EMS.Application.Services;

public sealed class EventService(IEventRepository events, IMemoryCache cache) : IEventService
{
    private static string EventDetailCacheKey(Guid id) => $"event:detail:{id}";
    private static string EventsPageCacheKey(int page, int pageSize) => $"events:paged:{page}:{pageSize}";

    public async Task<EventDetailDto> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new EventDetails
        {
            EventName = request.EventName,
            EventCategory = request.EventCategory,
            EventDate = request.EventDate,
            Description = request.Description,
            Status = request.Status
        };

        await events.AddAsync(entity, cancellationToken);
        BumpEventListCaches();
        return MapDetail(entity, []);
    }

    public async Task UpdateAsync(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new NotFoundException("Event not found.");

        entity.EventName = request.EventName;
        entity.EventCategory = request.EventCategory;
        entity.EventDate = request.EventDate;
        entity.Description = request.Description;
        entity.Status = request.Status;

        await events.UpdateAsync(entity, cancellationToken);
        cache.Remove(EventDetailCacheKey(eventId));
        BumpEventListCaches();
    }

    public async Task DeleteAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var entity = await events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new NotFoundException("Event not found.");

        await events.DeleteAsync(entity.EventId, cancellationToken);
        cache.Remove(EventDetailCacheKey(eventId));
        BumpEventListCaches();
    }

    public async Task<PagedResultDto<EventSummaryDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1) throw new ArgumentException("Page must be at least 1.", nameof(page));
        if (pageSize < 1 || pageSize > 100) throw new ArgumentException("Page size must be between 1 and 100.", nameof(pageSize));

        var cacheKey = EventsPageCacheKey(page, pageSize);
        if (cache.TryGetValue(cacheKey, out PagedResultDto<EventSummaryDto>? cached) && cached is not null)
            return cached;

        var (items, total) = await events.GetPagedAsync(page, pageSize, cancellationToken);
        var dto = new PagedResultDto<EventSummaryDto>(
            items.Select(e => new EventSummaryDto(e.EventId, e.EventName, e.EventCategory, e.EventDate, e.Status)).ToList(),
            page,
            pageSize,
            total);

        cache.Set(cacheKey, dto, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(45)
        });

        return dto;
    }

    public async Task<EventDetailDto> GetByIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var cacheKey = EventDetailCacheKey(eventId);
        if (cache.TryGetValue(cacheKey, out EventDetailDto? cached) && cached is not null)
            return cached;

        var entity = await events.GetByIdWithSessionsAsync(eventId, cancellationToken)
            ?? throw new NotFoundException("Event not found.");

        var sessions = entity.Sessions
            .OrderBy(s => s.SessionStart)
            .Select(s => new SessionBriefDto(
                s.SessionId,
                s.SessionTitle,
                s.SessionStart,
                s.SessionEnd,
                s.SpeakerId,
                s.Speaker?.SpeakerName))
            .ToList();

        var dto = MapDetail(entity, sessions);
        cache.Set(cacheKey, dto, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
        });

        return dto;
    }

    private void BumpEventListCaches()
    {
        for (var p = 1; p <= 20; p++)
        {
            for (var s = 1; s <= 50; s++)
                cache.Remove(EventsPageCacheKey(p, s));
        }
    }

    private static EventDetailDto MapDetail(EventDetails e, IReadOnlyList<SessionBriefDto> sessions) =>
        new(e.EventId, e.EventName, e.EventCategory, e.EventDate, e.Description, e.Status, sessions);
}

using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface IEventService
{
    Task<EventDetailDto> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<PagedResultDto<EventSummaryDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<EventDetailDto> GetByIdAsync(Guid eventId, CancellationToken cancellationToken = default);
}

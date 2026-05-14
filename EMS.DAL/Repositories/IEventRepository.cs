using EMS.DAL.Models;

namespace EMS.DAL.Repositories;

public interface IEventRepository : IRepository<EventDetails>
{
    Task<EventDetails?> GetByIdWithSessionsAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<List<EventDetails>> GetEventsWithSessionsAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<EventDetails> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}

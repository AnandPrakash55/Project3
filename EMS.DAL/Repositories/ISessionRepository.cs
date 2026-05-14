using EMS.DAL.Models;

namespace EMS.DAL.Repositories;

public interface ISessionRepository : IRepository<SessionInfo>
{
    Task<List<SessionInfo>> GetSessionsWithRelationsAsync(CancellationToken cancellationToken = default);
    Task<List<SessionInfo>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<SessionInfo> Items, int TotalCount)> GetPagedByEventIdAsync(
        Guid eventId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}

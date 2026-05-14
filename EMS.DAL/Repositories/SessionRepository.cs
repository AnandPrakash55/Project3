using EMS.DAL.Data;
using EMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.DAL.Repositories;

public class SessionRepository(EmsDbContext context) : Repository<SessionInfo>(context), ISessionRepository
{
    public async Task<List<SessionInfo>> GetSessionsWithRelationsAsync(CancellationToken cancellationToken = default)
        => await _context.Sessions
            .Include(s => s.Event)
            .Include(s => s.Speaker)
            .ToListAsync(cancellationToken);

    public async Task<List<SessionInfo>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
        => await _context.Sessions
            .Where(s => s.EventId == eventId)
            .Include(s => s.Speaker)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<SessionInfo> Items, int TotalCount)> GetPagedByEventIdAsync(
        Guid eventId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var filtered = _context.Sessions.AsNoTracking().Where(s => s.EventId == eventId);
        var total = await filtered.CountAsync(cancellationToken);
        var items = await filtered
            .OrderBy(s => s.SessionStart)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(s => s.Speaker)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}

using EMS.DAL.Data;
using EMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.DAL.Repositories;

public class EventRepository(EmsDbContext context) : Repository<EventDetails>(context), IEventRepository
{
    public async Task<EventDetails?> GetByIdWithSessionsAsync(Guid eventId, CancellationToken cancellationToken = default)
        => await _context.Events
            .Include(e => e.Sessions)
            .ThenInclude(s => s.Speaker)
            .FirstOrDefaultAsync(e => e.EventId == eventId, cancellationToken);

    public async Task<List<EventDetails>> GetEventsWithSessionsAsync(CancellationToken cancellationToken = default)
        => await _context.Events.Include(e => e.Sessions).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<EventDetails> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Events.AsNoTracking().OrderByDescending(e => e.EventDate);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}

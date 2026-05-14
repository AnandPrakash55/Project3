using EMS.DAL.Data;
using EMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.DAL.Repositories;

public class ParticipantEventRepository(EmsDbContext context)
    : Repository<ParticipantEventDetails>(context), IParticipantEventRepository
{
    public async Task<bool> IsRegisteredAsync(string email, Guid eventId, CancellationToken cancellationToken = default)
        => await _context.ParticipantEvents.AnyAsync(
            pe => pe.ParticipantEmailId == email && pe.EventId == eventId,
            cancellationToken);

    public async Task<List<ParticipantEventDetails>> GetByParticipantAsync(string email, CancellationToken cancellationToken = default)
        => await _context.ParticipantEvents
            .Include(pe => pe.Event)
            .Where(pe => pe.ParticipantEmailId == email)
            .ToListAsync(cancellationToken);
}

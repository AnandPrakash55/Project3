using EMS.DAL.Models;

namespace EMS.DAL.Repositories;

public interface IParticipantEventRepository : IRepository<ParticipantEventDetails>
{
    Task<bool> IsRegisteredAsync(string email, Guid eventId, CancellationToken cancellationToken = default);
    Task<List<ParticipantEventDetails>> GetByParticipantAsync(string email, CancellationToken cancellationToken = default);
}

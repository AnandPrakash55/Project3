using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface ISessionService
{
    Task<SessionDto> AddAsync(CreateSessionRequest request, CancellationToken cancellationToken = default);
    Task<SessionDto> AssignSpeakerAsync(Guid sessionId, AssignSpeakerRequest request, CancellationToken cancellationToken = default);
    Task<PagedResultDto<SessionDto>> GetByEventPagedAsync(Guid eventId, int page, int pageSize, CancellationToken cancellationToken = default);
}

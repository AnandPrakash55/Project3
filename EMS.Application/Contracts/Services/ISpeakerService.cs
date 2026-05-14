using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface ISpeakerService
{
    Task<SpeakerDto> AddAsync(CreateSpeakerRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid speakerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SpeakerDto>> GetAllAsync(CancellationToken cancellationToken = default);
}

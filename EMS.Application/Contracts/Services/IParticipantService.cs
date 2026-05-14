using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface IParticipantService
{
    Task RegisterForEventAsync(string participantEmail, RegisterForEventRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegisteredEventDto>> GetRegisteredEventsAsync(string participantEmail, CancellationToken cancellationToken = default);
    Task MarkAttendanceAsync(string participantEmail, MarkAttendanceRequest request, CancellationToken cancellationToken = default);
}

using EMS.DAL.Models;
using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;

namespace EMS.Application.Services;

public sealed class ParticipantService(
    IUserRepository users,
    IEventRepository events,
    IParticipantEventRepository registrations) : IParticipantService
{
    public async Task RegisterForEventAsync(string participantEmail, RegisterForEventRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByEmailAsync(participantEmail, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (!string.Equals(user.Role, "Participant", StringComparison.Ordinal))
            throw new ForbiddenException("Only participants can register for events.");

        if (await events.GetByIdAsync(request.EventId, cancellationToken) is null)
            throw new NotFoundException("Event not found.");

        if (await registrations.IsRegisteredAsync(participantEmail, request.EventId, cancellationToken))
            throw new ConflictException("Already registered for this event.");

        var registration = new ParticipantEventDetails
        {
            ParticipantEmailId = participantEmail,
            EventId = request.EventId,
            IsAttended = false
        };

        await registrations.AddAsync(registration, cancellationToken);
    }

    public async Task<IReadOnlyList<RegisteredEventDto>> GetRegisteredEventsAsync(string participantEmail, CancellationToken cancellationToken = default)
    {
        var list = await registrations.GetByParticipantAsync(participantEmail, cancellationToken);
        return list
            .Where(r => r.Event is not null)
            .Select(r => new RegisteredEventDto(r.Id, r.EventId, r.Event!.EventName, r.Event.EventDate, r.IsAttended))
            .OrderBy(r => r.EventDate)
            .ToList();
    }

    public async Task MarkAttendanceAsync(string participantEmail, MarkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        var registration = await registrations.GetByIdAsync(request.RegistrationId, cancellationToken)
            ?? throw new NotFoundException("Registration not found.");

        if (!string.Equals(registration.ParticipantEmailId, participantEmail, StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException("You can only update your own attendance.");

        registration.IsAttended = request.IsAttended;
        await registrations.UpdateAsync(registration, cancellationToken);
    }
}

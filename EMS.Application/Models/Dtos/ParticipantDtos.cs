using System.ComponentModel.DataAnnotations;

namespace EMS.Application.Dtos;

public sealed class RegisterForEventRequest
{
    [Required]
    public Guid EventId { get; init; }
}

public sealed record RegisteredEventDto(Guid RegistrationId, Guid EventId, string EventName, DateTime EventDate, bool IsAttended);

public sealed class MarkAttendanceRequest
{
    [Required]
    public Guid RegistrationId { get; init; }

    [Required]
    public bool IsAttended { get; init; }
}

using System.ComponentModel.DataAnnotations;

namespace EMS.Application.Dtos;

public sealed class CreateEventRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string EventName { get; init; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string EventCategory { get; init; } = string.Empty;

    [Required]
    public DateTime EventDate { get; init; }

    public string? Description { get; init; }

    [RegularExpression("Active|In-Active")]
    public string Status { get; init; } = "In-Active";
}

public sealed class UpdateEventRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string EventName { get; init; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string EventCategory { get; init; } = string.Empty;

    [Required]
    public DateTime EventDate { get; init; }

    public string? Description { get; init; }

    [Required, RegularExpression("Active|In-Active")]
    public string Status { get; init; } = string.Empty;
}

public sealed record EventSummaryDto(Guid EventId, string EventName, string EventCategory, DateTime EventDate, string Status);

public sealed record SessionBriefDto(Guid SessionId, string SessionTitle, DateTime SessionStart, DateTime SessionEnd, Guid? SpeakerId, string? SpeakerName);

public sealed record EventDetailDto(
    Guid EventId,
    string EventName,
    string EventCategory,
    DateTime EventDate,
    string? Description,
    string Status,
    IReadOnlyList<SessionBriefDto> Sessions);

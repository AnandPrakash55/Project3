using System.ComponentModel.DataAnnotations;

namespace EMS.Application.Dtos;

public sealed class CreateSessionRequest
{
    [Required]
    public Guid EventId { get; init; }

    [Required, StringLength(50, MinimumLength = 1)]
    public string SessionTitle { get; init; } = string.Empty;

    public string? Description { get; init; }

    [Required]
    public DateTime SessionStart { get; init; }

    [Required]
    public DateTime SessionEnd { get; init; }

    [Url]
    public string? SessionUrl { get; init; }
}

public sealed class AssignSpeakerRequest
{
    [Required]
    public Guid SpeakerId { get; init; }
}

public sealed record SessionDto(
    Guid SessionId,
    Guid EventId,
    string SessionTitle,
    string? Description,
    DateTime SessionStart,
    DateTime SessionEnd,
    string? SessionUrl,
    Guid? SpeakerId,
    string? SpeakerName);

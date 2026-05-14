using System.ComponentModel.DataAnnotations;

namespace EMS.Application.Dtos;

public sealed class CreateSpeakerRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string SpeakerName { get; init; } = string.Empty;
}

public sealed record SpeakerDto(Guid SpeakerId, string SpeakerName);

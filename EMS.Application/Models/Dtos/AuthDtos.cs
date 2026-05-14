using System.ComponentModel.DataAnnotations;

namespace EMS.Application.Dtos;

public sealed class RegisterParticipantRequest
{
    [Required, EmailAddress]
    public string EmailId { get; init; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string UserName { get; init; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 6)]
    public string Password { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, EmailAddress]
    public string EmailId { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc, string EmailId, string Role, string UserName);

public sealed record UserListItemDto(string EmailId, string UserName, string Role);

using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task RegisterParticipantAsync(RegisterParticipantRequest request, CancellationToken cancellationToken = default);
}

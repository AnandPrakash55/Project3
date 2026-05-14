using EMS.Application.Dtos;

namespace EMS.Application.Contracts.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default);
}

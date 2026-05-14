using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Dtos;

namespace EMS.Application.Services;

public sealed class UserService(IUserRepository users) : IUserService
{
    public async Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var all = await users.GetAllAsync(cancellationToken);
        return all
            .OrderBy(u => u.UserName)
            .Select(u => new UserListItemDto(u.EmailId, u.UserName, u.Role))
            .ToList();
    }
}

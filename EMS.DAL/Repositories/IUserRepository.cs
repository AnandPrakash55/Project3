using EMS.DAL.Models;

namespace EMS.DAL.Repositories;

public interface IUserRepository : IRepository<UserInfo>
{
    Task<UserInfo?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserInfo?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
}

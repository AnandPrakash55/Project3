using EMS.DAL.Data;
using EMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.DAL.Repositories;

public class UserRepository(EmsDbContext context) : Repository<UserInfo>(context), IUserRepository
{
    public async Task<UserInfo?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await _context.Users.FirstOrDefaultAsync(u => u.EmailId == email, cancellationToken);

    public async Task<UserInfo?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
        => await _context.Users.FirstOrDefaultAsync(
            u => u.EmailId == email && u.Password == password,
            cancellationToken);
}

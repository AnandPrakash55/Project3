using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EMS.DAL.Models;
using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EMS.Application.Services;

public sealed class AuthService(IUserRepository users, IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task RegisterParticipantAsync(RegisterParticipantRequest request, CancellationToken cancellationToken = default)
    {
        if (await users.GetByEmailAsync(request.EmailId, cancellationToken) is not null)
            throw new ConflictException("A user with this email already exists.");

        var entity = new UserInfo
        {
            EmailId = request.EmailId,
            UserName = request.UserName,
            Password = request.Password,
            Role = "Participant"
        };

        await users.AddAsync(entity, cancellationToken);
    }

    public Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        return LoginCoreAsync(request, cancellationToken);
    }

    private async Task<LoginResponse?> LoginCoreAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.GetByCredentialsAsync(request.EmailId, request.Password, cancellationToken);
        if (user is null) return null;

        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var token = CreateToken(user, expires);

        return new LoginResponse(token, expires, user.EmailId, user.Role, user.UserName);
    }

    private string CreateToken(UserInfo user, DateTime expiresAtUtc)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.EmailId),
            new(JwtRegisteredClaimNames.Email, user.EmailId),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

namespace AskHR.Infrastructure.Services;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Microsoft.Extensions.Options;

public sealed class AuthService : IAuthService
{
    private readonly DemoUserOptions _demoUsers;
    private readonly JwtOptions _jwtOptions;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IOptions<DemoUserOptions> demoUsers,
        IOptions<JwtOptions> jwtOptions,
        IJwtTokenService jwtTokenService)
    {
        _demoUsers = demoUsers.Value;
        _jwtOptions = jwtOptions.Value;
        _jwtTokenService = jwtTokenService;
    }

    public Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Task.FromResult<LoginResponse?>(null);
        }

        var user = _demoUsers.Users.FirstOrDefault(
            u => string.Equals(u.Username, request.Username, StringComparison.OrdinalIgnoreCase));

        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            return Task.FromResult<LoginResponse?>(null);
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Task.FromResult<LoginResponse?>(null);
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);
        var token = _jwtTokenService.CreateToken(user, expiresAt);

        return Task.FromResult<LoginResponse?>(new LoginResponse(
            token,
            expiresAt,
            user.DisplayName,
            user.EmployeeId));
    }
}

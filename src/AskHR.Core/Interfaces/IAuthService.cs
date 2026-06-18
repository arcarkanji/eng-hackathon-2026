namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
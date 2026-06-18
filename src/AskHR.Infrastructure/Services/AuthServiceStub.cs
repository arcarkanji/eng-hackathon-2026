namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class AuthServiceStub : IAuthService
{
    public Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult<LoginResponse?>(null);
}
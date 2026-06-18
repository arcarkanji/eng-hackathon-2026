namespace AskHR.Core.Interfaces;

using AskHR.Core.Configuration;

public interface IJwtTokenService
{
    string CreateToken(DemoUser user, DateTime expiresAt);
}

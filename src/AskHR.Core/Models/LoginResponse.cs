namespace AskHR.Core.Models;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    string DisplayName,
    string EmployeeId);
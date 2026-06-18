namespace AskHR.Core.Configuration;

public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUsers";
    public List<DemoUser> Users { get; set; } = [];
}

public sealed class DemoUser
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
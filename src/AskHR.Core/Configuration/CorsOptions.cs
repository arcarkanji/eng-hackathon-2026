namespace AskHR.Core.Configuration;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public List<string> AllowedOrigins { get; set; } = ["http://localhost:4200"];
}
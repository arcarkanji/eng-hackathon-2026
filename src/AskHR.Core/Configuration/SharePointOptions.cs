namespace AskHR.Core.Configuration;

public sealed class SharePointOptions
{
    public const string SectionName = "SharePoint";
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string SiteId { get; set; } = string.Empty;
    public string DriveId { get; set; } = string.Empty;
    public string RootFolderPath { get; set; } = "/HR";
    public string WebhookClientState { get; set; } = string.Empty;
    public List<string> CountryFolders { get; set; } = ["UK", "Italy", "Serbia"];
}
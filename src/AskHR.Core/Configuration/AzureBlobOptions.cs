namespace AskHR.Core.Configuration;

public sealed class AzureBlobOptions
{
    public const string SectionName = "AzureBlob";

    public string ConnectionString { get; set; } = string.Empty;
    public string ContainerName { get; set; } = "hr-documents";
    public List<string> CountryPrefixes { get; set; } = ["Serbia", "Albania"];
}

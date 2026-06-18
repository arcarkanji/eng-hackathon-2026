namespace AskHR.Infrastructure.SharePoint;

using AskHR.Core.Configuration;
using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

public sealed class SharePointGraphClientFactory
{
    private readonly SharePointOptions _options;

    public SharePointGraphClientFactory(IOptions<SharePointOptions> options) => _options = options.Value;

    public GraphServiceClient CreateClient()
    {
        var credential = new ClientSecretCredential(
            _options.TenantId,
            _options.ClientId,
            _options.ClientSecret);

        return new GraphServiceClient(credential, ["https://graph.microsoft.com/.default"]);
    }

    public bool IsConfigured() =>
        !string.IsNullOrWhiteSpace(_options.TenantId) &&
        !string.IsNullOrWhiteSpace(_options.ClientId) &&
        !string.IsNullOrWhiteSpace(_options.ClientSecret) &&
        !string.IsNullOrWhiteSpace(_options.DriveId);
}

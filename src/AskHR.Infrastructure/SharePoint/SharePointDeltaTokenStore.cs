namespace AskHR.Infrastructure.SharePoint;

using System.Collections.Concurrent;

public sealed class SharePointDeltaTokenStore
{
    private readonly ConcurrentDictionary<string, string> _tokens = new(StringComparer.OrdinalIgnoreCase);

    public string? GetToken(string country) => _tokens.TryGetValue(country, out var token) ? token : null;

    public void SetToken(string country, string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _tokens.TryRemove(country, out _);
            return;
        }

        _tokens[country] = token;
    }
}

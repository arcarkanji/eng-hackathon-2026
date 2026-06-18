# Azure Setup for AskHR

## Security

- Never commit API keys to git (`appsettings.Development.json` is gitignored).
- If a key was shared in chat or email, **rotate it** in Azure AI Foundry → your deployment → Keys.

## Azure AI Foundry (your setup)

Use the **resource Target URI** (not the project URI) for both chat and embeddings:

| Setting | Value |
|---------|-------|
| `AzureOpenAI:Endpoint` | `https://nasiskenderaj-ai-projec-resource.services.ai.azure.com` |
| `AzureOpenAI:ChatDeployment` | `gpt-5-mini` |
| `AzureOpenAI:EmbeddingDeployment` | `text-embedding-3-small` |
| `AzureOpenAI:ApiKey` | From Foundry → Deployments → Key |

Do **not** use the project endpoint (`.../api/projects/nasiskenderaj-ai-project`) in config — the .NET SDK uses the resource endpoint plus deployment names.

Example in `src/AskHR.Api/appsettings.Development.json`:

```json
"AzureOpenAI": {
  "Endpoint": "https://nasiskenderaj-ai-projec-resource.services.ai.azure.com",
  "ApiKey": "<your-key>",
  "ChatDeployment": "gpt-5-mini",
  "EmbeddingDeployment": "text-embedding-3-small"
}
```

Copy the same file to `src/AskHR.Worker/appsettings.Development.json`.

## Azure AI Search

| Setting | Value |
|---------|-------|
| `AzureSearch:Endpoint` | `https://ai-search-project-01.search.windows.net` |
| `AzureSearch:ApiKey` | Search service → Keys → Primary admin key |
| `AzureSearch:IndexName` | `askhr-documents` (created automatically on API startup) |

## Verify

1. Restart the API (stop debugger if running).
2. On startup you should **not** see: `Azure OpenAI/Search is not configured`.
3. You should see: `Azure AI Search index askhr-documents is ready.`
4. Dev seed data loads 3 sample chunks if the index is empty.

## Test ask flow

Login as `alice@company.com` / `Password123!`, then ask:

- English: "How many days of annual leave do I get?" → searches Serbia and Albania documents
- Serbian: "Koliko dana godišnjeg odmora imam?" → Serbia documents
- Albanian: "Sa ditë pushimi vjetor kam?" → Albania documents

If you previously seeded with the old UK/Italy data, delete the `askhr-documents` index in Azure Portal and restart the API to load the new Serbia/Albania samples.

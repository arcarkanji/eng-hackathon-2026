# AskHR Backend Setup

## Projects

| Project | Description |
|---------|-------------|
| `AskHR.Core` | Domain models, interfaces, configuration, prompts |
| `AskHR.Infrastructure` | Azure, SharePoint, and service implementations |
| `AskHR.Api` | Web API for auth, ask, translate, admin |
| `AskHR.Worker` | Background SharePoint sync and indexing |

## Prerequisites

- .NET 8 SDK
- Azure OpenAI, Azure AI Search, and SharePoint app registration (for full functionality)

## Local development

1. Copy `src/AskHR.Api/appsettings.Development.json.example` to `src/AskHR.Api/appsettings.Development.json` and fill in secrets.
2. Copy the same file to `src/AskHR.Worker/appsettings.Development.json` (Worker shares configuration shape).
3. Set a JWT signing key with at least 32 characters.

```bash
dotnet build
dotnet run --project src/AskHR.Api
dotnet run --project src/AskHR.Worker
```

## Health check

`GET /health` — no authentication required.

## API routes (scaffold)

- `POST /api/auth/login`
- `POST /api/ask` (authorized)
- `POST /api/answers/translate` (authorized)
- `POST /api/admin/reindex` (authorized, Admin role)
- `GET|POST /api/admin/sharepoint/webhook`
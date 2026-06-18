# AskHR — Multilingual HR RAG

Internal HR assistant for employees. Answers questions from country-specific HR PDFs stored in SharePoint, in English, Italian, or Serbian.

## Backend (scaffolded)

- **AskHR.Core** — domain models, interfaces, configuration, prompts
- **AskHR.Infrastructure** — service implementations (stubs for now)
- **AskHR.Api** — Web API (`/health`, auth, ask, translate, admin)
- **AskHR.Worker** — SharePoint sync background worker

See [docs/backend-setup.md](docs/backend-setup.md) for local setup.

```bash
dotnet build AskHR.sln
dotnet run --project src/AskHR.Api
dotnet run --project src/AskHR.Worker
```
# Azure Blob Ingestion

## Container layout

Upload PDFs to container `hr-documents`:

```
Serbia/your-policy.pdf
Albania/your-policy.pdf
```

## Config

```json
"AzureBlob": {
  "ConnectionString": "<from Storage account → Access keys>",
  "ContainerName": "hr-documents",
  "CountryPrefixes": [ "Serbia", "Albania" ]
}
```

Add to both `AskHR.Api` and `AskHR.Worker` `appsettings.Development.json`.

## First load

1. Restart API.
2. Login as `admin@company.com` / `Password123!`.
3. `POST /api/admin/reindex` with `{}`.

## Ongoing sync

```bash
cd src/AskHR.Worker
dotnet run
```

Polls every 15 minutes for new/changed/deleted blobs.

## Verify

Azure AI Search index `askhr-documents` document count increases; chat answers cite uploaded file names.

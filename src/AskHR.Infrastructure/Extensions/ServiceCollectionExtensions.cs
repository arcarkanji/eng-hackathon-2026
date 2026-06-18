namespace AskHR.Infrastructure.Extensions;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Services;
using AskHR.Infrastructure.BlobStorage;
using AskHR.Infrastructure.AzureOpenAI;
using AskHR.Infrastructure.Ingestion;
using AskHR.Infrastructure.Search;
using AskHR.Infrastructure.Services;
using AskHR.Infrastructure.SharePoint;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAskHRInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AzureOpenAIOptions>(configuration.GetSection(AzureOpenAIOptions.SectionName));
        services.Configure<AzureSearchOptions>(configuration.GetSection(AzureSearchOptions.SectionName));
        services.Configure<SharePointOptions>(configuration.GetSection(SharePointOptions.SectionName));
        services.Configure<AzureBlobOptions>(configuration.GetSection(AzureBlobOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<DemoUserOptions>(configuration.GetSection(DemoUserOptions.SectionName));
        services.Configure<LanguageCountryMappingOptions>(configuration.GetSection(LanguageCountryMappingOptions.SectionName));
        services.Configure<IngestionOptions>(configuration.GetSection(IngestionOptions.SectionName));

        services.AddSingleton<LanguageCountryMapper>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        if (IsAzureConfigured(configuration))
        {
            RegisterAzureServices(services, configuration);
            if (IsBlobConfigured(configuration))
            {
                RegisterBlobServices(services);
            }
            else if (IsSharePointConfigured(configuration))
            {
                RegisterSharePointServices(services);
            }
            else
            {
                RegisterIngestionStubs(services);
            }
        }
        else
        {
            RegisterStubServices(services);
        }

        return services;
    }

    private static void RegisterSharePointServices(IServiceCollection services)
    {
        services.AddSingleton<SharePointGraphClientFactory>();
        services.AddSingleton<SharePointDeltaTokenStore>();
        services.AddScoped<SharePointDocumentService>();
        services.AddScoped<PdfIndexingPipeline>();
        services.AddScoped<DocumentIngestionService>();
        services.AddScoped<IDocumentIngestionService>(sp => sp.GetRequiredService<DocumentIngestionService>());
        services.AddScoped<ISharePointSyncService, SharePointSyncService>();
        services.AddScoped<IBlobSyncService, BlobSyncServiceStub>();
    }

    private static void RegisterBlobServices(IServiceCollection services)
    {
        services.AddSingleton<BlobSyncStateStore>();
        services.AddScoped<BlobDocumentService>();
        services.AddScoped<PdfIndexingPipeline>();
        services.AddScoped<BlobDocumentIngestionService>();
        services.AddScoped<IDocumentIngestionService>(sp => sp.GetRequiredService<BlobDocumentIngestionService>());
        services.AddScoped<IBlobSyncService, BlobSyncService>();
        services.AddScoped<ISharePointSyncService, SharePointSyncServiceStub>();
    }

    private static void RegisterIngestionStubs(IServiceCollection services)
    {
        services.AddScoped<IDocumentIngestionService, DocumentIngestionServiceStub>();
        services.AddScoped<ISharePointSyncService, SharePointSyncServiceStub>();
        services.AddScoped<IBlobSyncService, BlobSyncServiceStub>();
    }

    private static void RegisterAzureServices(IServiceCollection services, IConfiguration configuration)
    {
        var searchOptions = configuration.GetSection(AzureSearchOptions.SectionName).Get<AzureSearchOptions>()!;

        services.AddSingleton(_ =>
            new SearchIndexClient(new Uri(searchOptions.Endpoint), new AzureKeyCredential(searchOptions.ApiKey)));

        services.AddSingleton(sp =>
            new SearchClient(
                new Uri(searchOptions.Endpoint),
                searchOptions.IndexName,
                new AzureKeyCredential(searchOptions.ApiKey)));

        services.AddSingleton<AzureOpenAIService>();
        services.AddSingleton<IEmbeddingService>(sp => sp.GetRequiredService<AzureOpenAIService>());
        services.AddSingleton<IOpenAIChatService>(sp => sp.GetRequiredService<AzureOpenAIService>());

        services.AddSingleton<ISearchIndexService, SearchIndexService>();
        services.AddScoped<IDocumentSearchService, DocumentSearchService>();
        services.AddScoped<IDocumentIndexWriter, DocumentIndexWriter>();
        services.AddScoped<ILanguageDetectionService, LanguageDetectionService>();
        services.AddScoped<IRagService, RagService>();
        services.AddScoped<ITranslationService, TranslationService>();
        services.AddScoped<DevelopmentSearchSeedService>();
    }

    private static bool IsSharePointConfigured(IConfiguration configuration) =>
        !string.IsNullOrWhiteSpace(configuration[$"{SharePointOptions.SectionName}:TenantId"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{SharePointOptions.SectionName}:ClientId"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{SharePointOptions.SectionName}:ClientSecret"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{SharePointOptions.SectionName}:DriveId"]);

    private static bool IsBlobConfigured(IConfiguration configuration) =>
        !string.IsNullOrWhiteSpace(configuration[$"{AzureBlobOptions.SectionName}:ConnectionString"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{AzureBlobOptions.SectionName}:ContainerName"]);

    private static void RegisterStubServices(IServiceCollection services)
    {
        services.AddSingleton<ISearchIndexService, NoOpSearchIndexService>();
        services.AddScoped<ILanguageDetectionService, LanguageDetectionServiceStub>();
        services.AddScoped<IDocumentSearchService, DocumentSearchServiceStub>();
        services.AddScoped<IRagService, RagServiceStub>();
        services.AddScoped<ITranslationService, TranslationServiceStub>();
        services.AddScoped<IDocumentIngestionService, DocumentIngestionServiceStub>();
        services.AddScoped<ISharePointSyncService, SharePointSyncServiceStub>();
        services.AddScoped<IBlobSyncService, BlobSyncServiceStub>();
    }

    public static bool IsBlobStorageConfigured(IConfiguration configuration) => IsBlobConfigured(configuration);

    public static bool IsSharePointStorageConfigured(IConfiguration configuration) => IsSharePointConfigured(configuration);

    private static bool IsAzureConfigured(IConfiguration configuration) =>
        !string.IsNullOrWhiteSpace(configuration[$"{AzureOpenAIOptions.SectionName}:Endpoint"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{AzureOpenAIOptions.SectionName}:ApiKey"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{AzureSearchOptions.SectionName}:Endpoint"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{AzureSearchOptions.SectionName}:ApiKey"]);

    public static async Task InitializeAskHRAsync(this IServiceProvider services, bool seedDevelopmentData)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        if (!IsAzureConfigured(configuration))
        {
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("AskHR.Startup");
            logger.LogWarning("Azure OpenAI/Search is not configured. RAG endpoints will use stub behavior.");
            return;
        }

        using var scope = services.CreateScope();
        var indexService = scope.ServiceProvider.GetRequiredService<ISearchIndexService>();
        await indexService.EnsureIndexExistsAsync();

        if (seedDevelopmentData && !IsBlobConfigured(configuration))
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DevelopmentSearchSeedService>();
            await seeder.SeedIfEmptyAsync();
        }
    }
}

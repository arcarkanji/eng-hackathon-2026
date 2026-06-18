namespace AskHR.Infrastructure.Extensions;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Services;
using AskHR.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAskHRInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AzureOpenAIOptions>(configuration.GetSection(AzureOpenAIOptions.SectionName));
        services.Configure<AzureSearchOptions>(configuration.GetSection(AzureSearchOptions.SectionName));
        services.Configure<SharePointOptions>(configuration.GetSection(SharePointOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<DemoUserOptions>(configuration.GetSection(DemoUserOptions.SectionName));
        services.Configure<LanguageCountryMappingOptions>(configuration.GetSection(LanguageCountryMappingOptions.SectionName));
        services.Configure<IngestionOptions>(configuration.GetSection(IngestionOptions.SectionName));

        services.AddSingleton<LanguageCountryMapper>();

        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ILanguageDetectionService, LanguageDetectionServiceStub>();
        services.AddScoped<IDocumentSearchService, DocumentSearchServiceStub>();
        services.AddScoped<IRagService, RagServiceStub>();
        services.AddScoped<ITranslationService, TranslationServiceStub>();
        services.AddScoped<IDocumentIngestionService, DocumentIngestionServiceStub>();
        services.AddScoped<ISharePointSyncService, SharePointSyncServiceStub>();

        return services;
    }
}
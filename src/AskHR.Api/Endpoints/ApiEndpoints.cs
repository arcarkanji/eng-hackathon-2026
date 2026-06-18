namespace AskHR.Api.Endpoints;

using System.Security.Claims;
using AskHR.Core.Configuration;
using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapPost("/auth/login", async (
            LoginRequest request,
            IAuthService authService,
            IValidator<LoginRequest> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Results.ValidationProblem(validation.ToDictionary());
            }

            var response = await authService.LoginAsync(request, cancellationToken);
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        })
        .WithName("Login")
        .WithOpenApi();

        var authorized = api.MapGroup("/").RequireAuthorization();

        authorized.MapPost("/ask", async (
            AskRequest request,
            IRagService ragService,
            IValidator<AskRequest> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Results.ValidationProblem(validation.ToDictionary());
            }

            var response = await ragService.AskAsync(request.Question.Trim(), cancellationToken);
            return Results.Ok(response);
        })
        .RequireRateLimiting("ask")
        .WithName("Ask")
        .WithOpenApi();

        authorized.MapPost("/answers/translate", async (
            TranslateAnswerRequest request,
            ITranslationService translationService,
            IValidator<TranslateAnswerRequest> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Results.ValidationProblem(validation.ToDictionary());
            }

            if (!SupportedLanguages.IsSupported(request.TargetLanguage))
            {
                return Results.Ok(new TranslateAnswerResponse(AppConstants.UnsupportedLanguageMessage, request.TargetLanguage));
            }

            var response = await translationService.TranslateAsync(request, cancellationToken);
            return Results.Ok(response);
        })
        .WithName("TranslateAnswer")
        .WithOpenApi();

        authorized.MapPost("/admin/reindex", async (
            ReindexRequest request,
            IDocumentIngestionService ingestionService,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole(AppConstants.AdminRole))
            {
                return Results.Forbid();
            }

            if (string.IsNullOrWhiteSpace(request.Country))
            {
                await ingestionService.ReindexAllAsync(cancellationToken);
            }
            else
            {
                await ingestionService.ReindexCountryAsync(request.Country, cancellationToken);
            }

            return Results.Accepted();
        })
        .WithName("Reindex")
        .WithOpenApi();

        api.MapGet("/admin/sharepoint/webhook", (
            [FromQuery] string validationToken) =>
            Results.Text(validationToken, "text/plain"))
        .WithName("SharePointWebhookValidation")
        .WithOpenApi();

        api.MapPost("/admin/sharepoint/webhook", async (
            [FromQuery] string? validationToken,
            [FromQuery] string? clientState,
            IOptions<SharePointOptions> sharePointOptions,
            IServiceScopeFactory scopeFactory,
            CancellationToken cancellationToken) =>
        {
            if (!string.IsNullOrWhiteSpace(validationToken))
            {
                return Results.Text(validationToken, "text/plain");
            }

            if (!string.IsNullOrWhiteSpace(sharePointOptions.Value.WebhookClientState) &&
                !string.Equals(clientState, sharePointOptions.Value.WebhookClientState, StringComparison.Ordinal))
            {
                return Results.Unauthorized();
            }

            _ = Task.Run(async () =>
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var syncService = scope.ServiceProvider.GetRequiredService<ISharePointSyncService>();
                await syncService.SyncChangesAsync(CancellationToken.None);
            }, cancellationToken);

            return Results.Accepted();
        })
        .WithName("SharePointWebhookNotification")
        .WithOpenApi();

        return app;
    }
}

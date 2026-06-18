namespace AskHR.Api.Endpoints;

using System.Security.Claims;
using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Microsoft.AspNetCore.Mvc;

public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapPost("/auth/login", async (
            LoginRequest request,
            IAuthService authService,
            CancellationToken cancellationToken) =>
        {
            var response = await authService.LoginAsync(request, cancellationToken);
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        })
        .WithName("Login")
        .WithOpenApi();

        var authorized = api.MapGroup("/").RequireAuthorization();

        authorized.MapPost("/ask", async (
            AskRequest request,
            IRagService ragService,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return Results.BadRequest(new { error = "Question is required." });
            }

            if (request.Question.Length > AppConstants.MaxQuestionLength)
            {
                return Results.BadRequest(new { error = $"Question must be at most {AppConstants.MaxQuestionLength} characters." });
            }

            var response = await ragService.AskAsync(request.Question.Trim(), cancellationToken);
            return Results.Ok(response);
        })
        .WithName("Ask")
        .WithOpenApi();

        authorized.MapPost("/answers/translate", async (
            TranslateAnswerRequest request,
            ITranslationService translationService,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Text) || string.IsNullOrWhiteSpace(request.TargetLanguage))
            {
                return Results.BadRequest(new { error = "Text and targetLanguage are required." });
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

        // Graph subscription validation uses GET; change notifications use POST.
        // Separate endpoints required — MapMethods + WithOpenApi throws at startup.
        api.MapGet("/admin/sharepoint/webhook", (
            [FromQuery] string validationToken) =>
            Results.Text(validationToken, "text/plain"))
        .WithName("SharePointWebhookValidation")
        .WithOpenApi();

        api.MapPost("/admin/sharepoint/webhook", (
            CancellationToken cancellationToken) =>
            Results.Accepted())
        .WithName("SharePointWebhookNotification")
        .WithOpenApi();

        return app;
    }
}
using AskHR.Core.Models;
using FluentValidation;

namespace AskHR.Api.Validation;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MaximumLength(200);
    }
}

public sealed class AskRequestValidator : AbstractValidator<AskRequest>
{
    public AskRequestValidator()
    {
        RuleFor(x => x.Question).NotEmpty().MaximumLength(2000);
    }
}

public sealed class TranslateAnswerRequestValidator : AbstractValidator<TranslateAnswerRequest>
{
    public TranslateAnswerRequestValidator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.TargetLanguage).NotEmpty().MaximumLength(10);
    }
}

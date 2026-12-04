using FluentValidation;

namespace MyRest.WebHost.Validators.Base;

public class GuidPresentationValidator : AbstractValidator<Guid>
{
    public GuidPresentationValidator()
    {
        RuleFor(id => id)
            .NotEmpty()
            .WithMessage("Укажите непустой идентификатор.");
    }
}
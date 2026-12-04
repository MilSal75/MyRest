using FluentValidation;
using MyRest.WebHost.Requests.Vacations;

namespace MyRest.WebHost.Validators.Vacations;

public class CreateVacationRequestValidator : AbstractValidator<CreateVacationRequest>
{
    public CreateVacationRequestValidator()
    {
        RuleFor(request => request.EndDate)
            .GreaterThanOrEqualTo(request => request.StartDate)
            .WithMessage("Дата окончания не может быть раньше даты начала.");
    }
}
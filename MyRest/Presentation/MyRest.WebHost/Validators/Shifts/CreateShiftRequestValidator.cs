using FluentValidation;
using MyRest.WebHost.Requests.Shifts;

namespace MyRest.WebHost.Validators.Shifts;

public class CreateShiftRequestValidator : AbstractValidator<CreateShiftRequest>
{
    public CreateShiftRequestValidator()
    {
        RuleFor(request => request.DurationHours)
            .InclusiveBetween(1d, 12d)
            .WithMessage("Длительность смены должна быть от 1 до 12 часов.");
    }
}
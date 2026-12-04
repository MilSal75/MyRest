using FluentValidation;
using MyRest.WebHost.Requests.Vacations;
using MyRest.WebHost.Validators.Base;

namespace MyRest.WebHost.Validators.Vacations;

public class VacationDecisionRequestValidator : AbstractValidator<VacationDecisionRequest>
{
    public VacationDecisionRequestValidator()
    {
        RuleFor(request => request.ManagerId)
            .SetValidator(new GuidPresentationValidator());
    }
}
using FluentValidation;
using MyRest.WebHost.Requests.Employees;
using MyRest.WebHost.Validators.Base;

namespace MyRest.WebHost.Validators.Employees;

public class HireEmployeeRequestValidator : AbstractValidator<HireEmployeeRequest>
{
    public HireEmployeeRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty()
            .SetValidator(new PersonNamePresentationValidator());
        RuleFor(request => request.LastName).NotEmpty()
            .SetValidator(new PersonNamePresentationValidator());
        RuleFor(request => request.Phone).NotEmpty()
            .SetValidator(new PhonePresentationValidator());
    }
}
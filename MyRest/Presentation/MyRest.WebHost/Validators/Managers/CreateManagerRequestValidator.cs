using FluentValidation;
using MyRest.WebHost.Requests.Managers;
using MyRest.WebHost.Validators.Base;

namespace MyRest.WebHost.Validators.Managers;

public class CreateManagerRequestValidator : AbstractValidator<CreateManagerRequest>
{
    public CreateManagerRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty()
            .SetValidator(new PersonNamePresentationValidator());
        RuleFor(request => request.LastName).NotEmpty()
            .SetValidator(new PersonNamePresentationValidator());
        RuleFor(request => request.Phone).NotEmpty()
            .SetValidator(new PhonePresentationValidator());
    }
}
using FluentValidation;
using MyRest.Domain.ValueObjects.Validators;

namespace MyRest.WebHost.Validators.Base;

public class PersonNamePresentationValidator : AbstractValidator<string>
{
    public PersonNamePresentationValidator()
    {
        RuleFor(value => value)
            .Length(PersonNameValidator.MIN_LENGTH, PersonNameValidator.MAX_LENGTH);
    }
}
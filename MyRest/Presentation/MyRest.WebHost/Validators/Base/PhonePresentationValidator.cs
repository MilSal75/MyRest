using FluentValidation;
using MyRest.Domain.ValueObjects.Validators;

namespace MyRest.WebHost.Validators.Base;

public class PhonePresentationValidator : AbstractValidator<string>
{
    public PhonePresentationValidator()
    {
        RuleFor(value => value)
            .Length(PhoneNumberValidator.MIN_LENGTH, PhoneNumberValidator.MAX_LENGTH);
    }
}
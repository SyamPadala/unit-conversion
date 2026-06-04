namespace UnitConversion.API.Validators;

using FluentValidation;
using Models;

public class ConversionRequestValidator : AbstractValidator<ConversionRequest>
{
    public ConversionRequestValidator()
    {
        RuleFor(x => x.FromUnit)
            .NotEmpty().WithMessage("'fromUnit' is required.");

        RuleFor(x => x.ToUnit)
            .NotEmpty().WithMessage("'toUnit' is required.");
    }
}

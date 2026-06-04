namespace UnitConversion.Core.Services;

using Models;
using Registry;
using Validators;

public class ConversionService : IConversionService
{
    private readonly UnitRegistry _registry;
    private readonly ConversionValidator _validator;

    public ConversionService(UnitRegistry registry, ConversionValidator validator)
    {
        _registry = registry;
        _validator = validator;
    }

    public (ConversionResult? Result, string? Error) Convert(double value, string fromUnit, string toUnit)
    {
        var (isValid, error) = _validator.Validate(fromUnit, toUnit);
        if (!isValid)
            return (null, error);

        _registry.TryGetUnit(fromUnit, out var from);
        _registry.TryGetUnit(toUnit, out var to);

        // Convert to base unit, then from base unit to target
        var valueInBase = value * from!.Factor + from.Offset;
        var result = (valueInBase - to!.Offset) / to.Factor;

        return (new ConversionResult(value, fromUnit, toUnit, Math.Round(result, 6)), null);
    }
}

namespace UnitConversion.Core.Validators;

using Models;
using Registry;

public class ConversionValidator
{
    private readonly UnitRegistry _registry;

    public ConversionValidator(UnitRegistry registry)
    {
        _registry = registry;
    }

    public (bool IsValid, string? ErrorMessage) Validate(string fromUnit, string toUnit)
    {
        if (!_registry.TryGetUnit(fromUnit, out var from))
            return (false, $"Unknown unit '{fromUnit}'. Please check the unit name and try again.");

        if (!_registry.TryGetUnit(toUnit, out var to))
            return (false, $"Unknown unit '{toUnit}'. Please check the unit name and try again.");

        if (from!.Category != to!.Category)
            return (false, $"Cannot convert '{fromUnit}' ({from.Category}) to '{toUnit}' ({to.Category}). Both units must belong to the same category.");

        return (true, null);
    }
}

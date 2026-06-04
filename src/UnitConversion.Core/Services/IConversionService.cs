namespace UnitConversion.Core.Services;

using Models;

public interface IConversionService
{
    (ConversionResult? Result, string? Error) Convert(double value, string fromUnit, string toUnit);
}

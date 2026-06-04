namespace UnitConversion.Core.Models;

public record ConversionResult(
    double InputValue,
    string FromUnit,
    string ToUnit,
    double Result);

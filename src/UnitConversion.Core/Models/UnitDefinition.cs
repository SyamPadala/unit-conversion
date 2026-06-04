namespace UnitConversion.Core.Models;

public record UnitDefinition(
    string Name,
    UnitCategory Category,
    double Factor,
    double Offset = 0);

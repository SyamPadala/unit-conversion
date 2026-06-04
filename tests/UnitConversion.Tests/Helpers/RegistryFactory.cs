namespace UnitConversion.Tests.Helpers;

using UnitConversion.Core.Models;
using UnitConversion.Core.Registry;

public static class RegistryFactory
{
    public static UnitRegistry Create() => new(new[]
    {
        new UnitConfig { Name = "meter",      Category = "Length",      Factor = 1.0 },
        new UnitConfig { Name = "kilometer",  Category = "Length",      Factor = 1000.0 },
        new UnitConfig { Name = "centimeter", Category = "Length",      Factor = 0.01 },
        new UnitConfig { Name = "mile",       Category = "Length",      Factor = 1609.344 },
        new UnitConfig { Name = "foot",       Category = "Length",      Factor = 0.3048 },
        new UnitConfig { Name = "inch",       Category = "Length",      Factor = 0.0254 },
        new UnitConfig { Name = "kelvin",     Category = "Temperature", Factor = 1.0,          Offset = 0 },
        new UnitConfig { Name = "celsius",    Category = "Temperature", Factor = 1.0,          Offset = 273.15 },
        new UnitConfig { Name = "fahrenheit", Category = "Temperature", Factor = 0.5555555556, Offset = 255.3722222222 },
        new UnitConfig { Name = "kilogram",   Category = "Weight",      Factor = 1.0 },
        new UnitConfig { Name = "gram",       Category = "Weight",      Factor = 0.001 },
        new UnitConfig { Name = "pound",      Category = "Weight",      Factor = 0.45359237 },
        new UnitConfig { Name = "ounce",      Category = "Weight",      Factor = 0.0283495231 },
    });
}

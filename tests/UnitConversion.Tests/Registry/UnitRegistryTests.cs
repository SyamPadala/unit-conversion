namespace UnitConversion.Tests.Registry;

using UnitConversion.Core.Models;
using UnitConversion.Core.Registry;
using UnitConversion.Tests.Helpers;

public class UnitRegistryTests
{
    private readonly UnitRegistry _registry = RegistryFactory.Create();

    [Theory]
    [InlineData("meter",       UnitCategory.Length)]
    [InlineData("kilometer",   UnitCategory.Length)]
    [InlineData("foot",        UnitCategory.Length)]
    [InlineData("inch",        UnitCategory.Length)]
    [InlineData("celsius",     UnitCategory.Temperature)]
    [InlineData("fahrenheit",  UnitCategory.Temperature)]
    [InlineData("kelvin",      UnitCategory.Temperature)]
    [InlineData("kilogram",    UnitCategory.Weight)]
    [InlineData("pound",       UnitCategory.Weight)]
    [InlineData("gram",        UnitCategory.Weight)]
    public void TryGetUnit_KnownUnit_ReturnsCorrectCategory(string unit, UnitCategory expectedCategory)
    {
        var found = _registry.TryGetUnit(unit, out var definition);

        Assert.True(found);
        Assert.Equal(expectedCategory, definition!.Category);
    }

    [Fact]
    public void TryGetUnit_UnknownUnit_ReturnsFalse()
    {
        var found = _registry.TryGetUnit("parsec", out _);

        Assert.False(found);
    }

    [Theory]
    [InlineData("METER")]
    [InlineData("Celsius")]
    [InlineData("KILOGRAM")]
    public void TryGetUnit_IsCaseInsensitive(string unit)
    {
        var found = _registry.TryGetUnit(unit, out _);

        Assert.True(found);
    }

    [Fact]
    public void GetAll_ReturnsAllRegisteredUnits()
    {
        var units = _registry.GetAll();

        Assert.NotEmpty(units);
    }
}

namespace UnitConversion.Tests.Services;

using UnitConversion.Core.Registry;
using UnitConversion.Core.Services;
using UnitConversion.Core.Validators;
using UnitConversion.Tests.Helpers;

public class ConversionServiceTests
{
    private readonly ConversionService _service;

    public ConversionServiceTests()
    {
        var registry = RegistryFactory.Create();
        var validator = new ConversionValidator(registry);
        _service = new ConversionService(registry, validator);
    }

    [Theory]
    [InlineData(1,    "kilometer", "meter",    1000.0)]
    [InlineData(1,    "meter",     "foot",     3.28084)]
    [InlineData(1,    "mile",      "kilometer",1.609344)]
    [InlineData(100,  "centimeter","meter",    1.0)]
    public void Convert_LengthUnits_ReturnsCorrectResult(double value, string from, string to, double expected)
    {
        var (result, error) = _service.Convert(value, from, to);

        Assert.Null(error);
        Assert.NotNull(result);
        Assert.Equal(expected, result!.Result, precision: 3);
    }

    [Theory]
    [InlineData(0,    "celsius",    "fahrenheit", 32.0)]
    [InlineData(100,  "celsius",    "fahrenheit", 212.0)]
    [InlineData(0,    "celsius",    "kelvin",     273.15)]
    [InlineData(-40,  "celsius",    "fahrenheit", -40.0)]
    [InlineData(32,   "fahrenheit", "celsius",    0.0)]
    public void Convert_TemperatureUnits_ReturnsCorrectResult(double value, string from, string to, double expected)
    {
        var (result, error) = _service.Convert(value, from, to);

        Assert.Null(error);
        Assert.NotNull(result);
        Assert.Equal(expected, result!.Result, precision: 2);
    }

    [Theory]
    [InlineData(1,   "kilogram", "pound",    2.20462)]
    [InlineData(1,   "pound",    "kilogram", 0.453592)]
    [InlineData(1000,"gram",     "kilogram", 1.0)]
    public void Convert_WeightUnits_ReturnsCorrectResult(double value, string from, string to, double expected)
    {
        var (result, error) = _service.Convert(value, from, to);

        Assert.Null(error);
        Assert.NotNull(result);
        Assert.Equal(expected, result!.Result, precision: 3);
    }

    [Fact]
    public void Convert_SameUnit_ReturnsSameValue()
    {
        var (result, error) = _service.Convert(42, "meter", "meter");

        Assert.Null(error);
        Assert.Equal(42, result!.Result);
    }

    [Fact]
    public void Convert_DifferentCategories_ReturnsError()
    {
        var (result, error) = _service.Convert(100, "celsius", "kilogram");

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void Convert_UnknownFromUnit_ReturnsError()
    {
        var (result, error) = _service.Convert(100, "parsec", "meter");

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void Convert_UnknownToUnit_ReturnsError()
    {
        var (result, error) = _service.Convert(100, "meter", "lightyear");

        Assert.Null(result);
        Assert.NotNull(error);
    }
}

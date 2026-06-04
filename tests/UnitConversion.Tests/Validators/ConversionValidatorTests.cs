namespace UnitConversion.Tests.Validators;

using UnitConversion.Core.Registry;
using UnitConversion.Core.Validators;
using UnitConversion.Tests.Helpers;

public class ConversionValidatorTests
{
    private readonly ConversionValidator _validator;

    public ConversionValidatorTests()
    {
        var registry = RegistryFactory.Create();
        _validator = new ConversionValidator(registry);
    }

    [Fact]
    public void Validate_ValidSameCategory_IsValid()
    {
        var (isValid, error) = _validator.Validate("meter", "foot");

        Assert.True(isValid);
        Assert.Null(error);
    }

    [Fact]
    public void Validate_DifferentCategories_IsInvalid()
    {
        var (isValid, error) = _validator.Validate("celsius", "kilogram");

        Assert.False(isValid);
        Assert.NotNull(error);
        Assert.Contains("category", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_UnknownFromUnit_IsInvalid()
    {
        var (isValid, error) = _validator.Validate("xyz", "meter");

        Assert.False(isValid);
        Assert.NotNull(error);
        Assert.Contains("xyz", error);
    }

    [Fact]
    public void Validate_UnknownToUnit_IsInvalid()
    {
        var (isValid, error) = _validator.Validate("meter", "xyz");

        Assert.False(isValid);
        Assert.NotNull(error);
        Assert.Contains("xyz", error);
    }

    [Fact]
    public void Validate_SameUnit_IsValid()
    {
        var (isValid, _) = _validator.Validate("celsius", "celsius");

        Assert.True(isValid);
    }
}

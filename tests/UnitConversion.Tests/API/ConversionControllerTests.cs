namespace UnitConversion.Tests.API;

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversion.API.Models;

public class ConversionControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Convert_ValidRequest_Returns200WithResult()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "celsius", ToUnit = "fahrenheit" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(212, result!.Result, precision: 2);
        Assert.Equal("celsius", result.FromUnit);
        Assert.Equal("fahrenheit", result.ToUnit);
    }

    [Fact]
    public async Task Convert_LengthConversion_Returns200WithResult()
    {
        var request = new ConversionRequest { Value = 1, FromUnit = "kilometer", ToUnit = "meter" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1000, result!.Result, precision: 2);
    }

    [Fact]
    public async Task Convert_UnknownUnit_Returns400WithError()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "parsec", ToUnit = "meter" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Convert_DifferentCategories_Returns400WithError()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "celsius", ToUnit = "kilogram" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Convert_EmptyFromUnit_Returns400()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "", ToUnit = "fahrenheit" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Convert_EmptyToUnit_Returns400()
    {
        var request = new ConversionRequest { Value = 100, FromUnit = "celsius", ToUnit = "" };

        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

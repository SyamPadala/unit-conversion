namespace UnitConversion.API.Swagger;

using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class UnitSchemaFilter : ISchemaFilter
{
    private static readonly List<IOpenApiAny> ValidUnits =
    [
        new OpenApiString("meter"),
        new OpenApiString("kilometer"),
        new OpenApiString("centimeter"),
        new OpenApiString("millimeter"),
        new OpenApiString("mile"),
        new OpenApiString("yard"),
        new OpenApiString("foot"),
        new OpenApiString("inch"),
        new OpenApiString("celsius"),
        new OpenApiString("fahrenheit"),
        new OpenApiString("kelvin"),
        new OpenApiString("kilogram"),
        new OpenApiString("gram"),
        new OpenApiString("milligram"),
        new OpenApiString("tonne"),
        new OpenApiString("pound"),
        new OpenApiString("ounce"),
    ];

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type != typeof(ConversionRequest)) return;

        if (schema.Properties.TryGetValue("fromUnit", out var fromUnit))
            fromUnit.Enum = ValidUnits;

        if (schema.Properties.TryGetValue("toUnit", out var toUnit))
            toUnit.Enum = ValidUnits;
    }
}

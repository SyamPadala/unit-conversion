using UnitConversion.API.Swagger;
using UnitConversion.API.Validators;
using UnitConversion.Core.Models;
using UnitConversion.Core.Registry;
using UnitConversion.Core.Services;
using UnitConversion.Core.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("units.json", optional: false, reloadOnChange: true);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Unit Conversion API",
        Version = "v1",
        Description = "A RESTful API for converting numerical values between units of measurement."
    });

    options.SchemaFilter<UnitSchemaFilter>();

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var unitConfigs = builder.Configuration.GetSection("Units").Get<List<UnitConfig>>()
    ?? throw new InvalidOperationException("No units found in units.json. Please check the configuration.");

builder.Services.AddSingleton<UnitRegistry>(new UnitRegistry(unitConfigs));
builder.Services.AddSingleton<ConversionValidator>();
builder.Services.AddSingleton<ConversionRequestValidator>();
builder.Services.AddScoped<IConversionService, ConversionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }

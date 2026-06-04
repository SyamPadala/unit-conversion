namespace UnitConversion.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using Models;
using UnitConversion.Core.Services;
using Validators;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly ConversionRequestValidator _requestValidator;

    public ConversionController(IConversionService conversionService, ConversionRequestValidator requestValidator)
    {
        _conversionService = conversionService;
        _requestValidator = requestValidator;
    }

    /// <summary>
    /// Converts a numerical value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion request containing the value, source unit, and target unit.</param>
    /// <returns>The converted value with input and output unit details.</returns>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        var validation = _requestValidator.Validate(request);
        if (!validation.IsValid)
        {
            var messages = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
            return BadRequest(new ErrorResponse(messages));
        }

        var (result, error) = _conversionService.Convert(request.Value, request.FromUnit, request.ToUnit);
        if (error is not null)
            return BadRequest(new ErrorResponse(error));

        return Ok(new ConversionResponse
        {
            InputValue = result!.InputValue,
            FromUnit = result.FromUnit,
            ToUnit = result.ToUnit,
            Result = result.Result
        });
    }
}

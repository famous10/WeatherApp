using Microsoft.AspNetCore.Mvc;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/v1/weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    // GET api/v1/weather/current?q=Lagos
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { code = "MISSING_QUERY", message = "Query parameter 'q' is required." });

        var result = await _weatherService.GetCurrentWeatherAsync(q, ct);
        return Ok(result);
    }

    // GET api/v1/weather/forecast?q=Lagos&days=3
    [HttpGet("forecast")]
    public async Task<IActionResult> GetForecast([FromQuery] string q, [FromQuery] int days = 3, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { code = "MISSING_QUERY", message = "Query parameter 'q' is required." });

        var result = await _weatherService.GetForecastAsync(q, days, ct);
        return Ok(result);
    }

    // GET api/v1/weather/search?q=Lag
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
    {
        var result = await _weatherService.SearchLocationsAsync(q, ct);
        return Ok(result);
    }
}

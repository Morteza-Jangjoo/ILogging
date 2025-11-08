using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LoggingDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly ILogger<WeatherController> _logger;

        public WeatherController(ILogger<WeatherController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetWeather()
        {
            using (_logger.BeginScope("RequestId: {RequestId}", Guid.NewGuid()))
            {
                _logger.LogInformation("Weather endpoint called at {Time}", DateTime.UtcNow);

                try
                {
                    var forecasts = new[]
                    {
                        new { Day = "Monday", Weather = "Sunny" },
                        new { Day = "Tuesday", Weather = "Cloudy" },
                        new { Day = "Wednesday", Weather = "Rainy" }
                    };

                    _logger.LogDebug("Fetched {Count} weather records", forecasts.Length);

                    return Ok(forecasts);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while fetching weather data");
                    return StatusCode(500, "Internal server error");
                }
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace Talabat_APIs.Controllers
{
    [ApiController]
    //[Route("[controller]")]//Path elly hnktbu 3shan nwsl ll controller => baseURL/WeatherForecast
    [Route("api/[controller]")]//Path elly hnktbu 3shan nwsl ll controller => baseURL/api/WeatherForecast
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        //Endpoit not action
        [HttpGet(Name = "GetWeatherForecast")] //n8ir esmha fi elroute
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

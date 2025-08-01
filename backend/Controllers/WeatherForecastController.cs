using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Genbee.Source.WebAPI.Services;
using System.Threading.Tasks;

namespace Genbee.Source.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherForecastService _weatherForecastService;
        private readonly string _scopeRequiredByApi;

        public WeatherForecastController(IWeatherForecastService weatherForecastService, string scopeRequiredByApi)
        {
            _weatherForecastService = weatherForecastService;
            _scopeRequiredByApi = scopeRequiredByApi;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            HttpContext.VerifyUserHasAnyAcceptedScope(_scopeRequiredByApi);
            var forecast = await _weatherForecastService.GetForecast();
            return Ok(forecast);
        }
    }
}
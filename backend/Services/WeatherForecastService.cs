using System;
using System.Linq;
using System.Threading.Tasks;
using Genbee.Source.WebAPI.Models;

namespace Genbee.Source.WebAPI.Services
{
    public interface IWeatherForecastService
    {
        Task<WeatherForecast[]> GetForecast();
    }

    public class WeatherForecastService : IWeatherForecastService
    {
        private readonly string[] _summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        public Task<WeatherForecast[]> GetForecast()
        {
            var forecast = Enumerable.Range(1, 5).Select(index =>
                    new WeatherForecast
                    (
                        DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                        Random.Shared.Next(-20, 55),
                        _summaries[Random.Shared.Next(_summaries.Length)]
                    ))
                .ToArray();

            return Task.FromResult(forecast);
        }
    }
}
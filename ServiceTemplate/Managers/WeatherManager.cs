using System;
using Microsoft.Extensions.Options;
using ServiceTemplate.Managers.Config;
using ServiceTemplate.Models;

namespace ServiceTemplate.Managers
{
    public class WeatherManager : IWeatherManager
    {
        private readonly IWebRequestManager _webRequestManager;
        private readonly WeatherConfig _weatherConfig;

        public WeatherManager(IWebRequestManager webRequestManager, IOptions<WeatherConfig> options)
        {
            _webRequestManager = webRequestManager ?? throw new ArgumentNullException(nameof(webRequestManager));
            _weatherConfig = options?.Value ?? throw new ArgumentNullException(nameof(options));

        }
        public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastAsync()
        {
            var summaries = new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };
            var results = new List<WeatherForecast>();
            for (int i = 0; i < 5; i++)
            {
                var tempC = Random.Shared.Next(-20, 55);
                var temp = _weatherConfig.TempUnits == "F" ? (32 + (int)(tempC / 0.5556)) : tempC;

                results.Add(new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                    string.Concat(temp, _weatherConfig.TempUnits),
                    GetSummary(tempC)
                ));
            }

            return results;
        }

        private string GetSummary(int temp)
        {
            switch (temp)
            {
                case < 0:
                    return "Freezing";
                case < 5:
                    return "Bracing";
                case < 10:
                    return "Chilly";
                case < 15:
                    return "Cool";
                case < 20:
                    return "Mild";
                case < 25:
                    return "Warm";
                case < 30:
                    return "Balmy";
                case < 35:
                    return "Hot";
                case < 40:
                    return "Sweltering";
                default:
                    return "Scorching";
            }
        }
    }
}

using Microsoft.AspNetCore.Http.HttpResults;
using ServiceTemplate.Managers;
using ServiceTemplate.Models;

namespace ServiceTemplate.Endpoints
{
    public static class WeatherEndpoints
    {
        public static WebApplication RegisterWeatherEndpoints(this WebApplication app)
        {
            var weather = app.MapGroup("api/weather");

            weather.MapGet("forecast", Forcast);

            return app;
        }

        private static async Task<Results<Ok<IEnumerable<WeatherForecast>>, ProblemHttpResult>> Forcast(IWeatherManager weatherManager)
        {
            var result = await weatherManager.GetWeatherForecastAsync();
            if (!result.Any())
            {
                return TypedResults.Problem("Failed to fetch weather data.");
            }
            return TypedResults.Ok(result);
        }
    }
}

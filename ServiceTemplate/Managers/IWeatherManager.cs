using ServiceTemplate.Models;

namespace ServiceTemplate.Managers
{
    public interface IWeatherManager
    {
        Task<IEnumerable<WeatherForecast>> GetWeatherForecastAsync();
    }
}
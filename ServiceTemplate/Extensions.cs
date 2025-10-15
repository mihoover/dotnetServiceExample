using ServiceTemplate.Managers;
using ServiceTemplate.Managers.Config;

namespace ServiceTemplate
{
    public static class Extensions
    {
        public static IServiceCollection AddWeatherManager(this IServiceCollection services)
        {
            services.AddSingleton<IWeatherManager, WeatherManager>();
            services.AddOptions<WeatherConfig>()
                .BindConfiguration(WeatherConfig.ConfigSectionName)
                .ValidateDataAnnotations();
            return services;
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ServiceTemplate.Managers.Config
{
    public class WeatherConfig
    {
        public static readonly string ConfigSectionName = "Weather";

        [Required]
        public string TempUnits { get; set; } = "F";

    }
}

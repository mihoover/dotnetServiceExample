namespace ServiceTemplate.Models
{
    public record WeatherForecast(DateOnly Date, string Temperature, string? Summary)
    {
        //public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
}

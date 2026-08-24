namespace ApiTesteAction
{
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.55333232232323523s6);

        public string? Summary { get; set; }
    }
}

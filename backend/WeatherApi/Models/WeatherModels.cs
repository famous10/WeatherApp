namespace WeatherApi.Models
{

// ---- Outbound DTOs (what our API returns to the React frontend) ----

public record LocationDto(
    string Name,
    string Region,
    string Country,
    double Lat,
    double Lon,
    string LocalTime
);

public record CurrentWeatherDto(
    LocationDto Location,
    double TempC,
    double FeelsLikeC,
    string ConditionText,
    string ConditionIcon,
    double WindKph,
    int Humidity,
    double UvIndex,
    string LastUpdated
);

public record ForecastDayDto(
    string Date,
    double MaxTempC,
    double MinTempC,
    double AvgTempC,
    string ConditionText,
    string ConditionIcon,
    int ChanceOfRain
);

public record ForecastResponseDto(
    LocationDto Location,
    List<ForecastDayDto> Days
);

public record SearchResultDto(
    long Id,
    string Name,
    string Region,
    string Country,
    double Lat,
    double Lon
);

public record ApiErrorDto(
    string Code,
    string Message
);

}

// ---- Internal DTOs used only to deserialize WeatherAPI.com's raw JSON ----
// Kept separate from the outbound DTOs above so a change in WeatherAPI's
// response shape never leaks directly to the frontend contract.

namespace WeatherApi.Models.External
{
    public class WeatherApiLocation
    {
        public string Name { get; set; } = "";
        public string Region { get; set; } = "";
        public string Country { get; set; } = "";
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Localtime { get; set; } = "";
    }

    public class WeatherApiCondition
    {
        public string Text { get; set; } = "";
        public string Icon { get; set; } = "";
    }

    public class WeatherApiCurrent
    {
        public double Temp_c { get; set; }
        public double Feelslike_c { get; set; }
        public WeatherApiCondition Condition { get; set; } = new();
        public double Wind_kph { get; set; }
        public int Humidity { get; set; }
        public double Uv { get; set; }
        public string Last_updated { get; set; } = "";
    }

    public class WeatherApiCurrentResponse
    {
        public WeatherApiLocation Location { get; set; } = new();
        public WeatherApiCurrent Current { get; set; } = new();
    }

    public class WeatherApiDay
    {
        public double Maxtemp_c { get; set; }
        public double Mintemp_c { get; set; }
        public double Avgtemp_c { get; set; }
        public WeatherApiCondition Condition { get; set; } = new();
        public int Daily_chance_of_rain { get; set; }
    }

    public class WeatherApiForecastDay
    {
        public string Date { get; set; } = "";
        public WeatherApiDay Day { get; set; } = new();
    }

    public class WeatherApiForecast
    {
        public List<WeatherApiForecastDay> Forecastday { get; set; } = new();
    }

    public class WeatherApiForecastResponse
    {
        public WeatherApiLocation Location { get; set; } = new();
        public WeatherApiForecast Forecast { get; set; } = new();
    }

    public class WeatherApiSearchResult
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string Region { get; set; } = "";
        public string Country { get; set; } = "";
        public double Lat { get; set; }
        public double Lon { get; set; }
    }

    public class WeatherApiErrorEnvelope
    {
        public WeatherApiErrorBody Error { get; set; } = new();
    }

    public class WeatherApiErrorBody
    {
        public int Code { get; set; }
        public string Message { get; set; } = "";
    }
}

using System.Net;
using System.Text.Json;
using WeatherApi.Models;
using WeatherApi.Models.External;

namespace WeatherApi.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<WeatherService> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public WeatherService(HttpClient httpClient, IConfiguration config, ILogger<WeatherService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    private bool HasRealApiKey => _config["WeatherApi:ApiKey"] is string key && !string.IsNullOrWhiteSpace(key) && key != "YOUR_WEATHERAPI_KEY_HERE";

    private string ApiKey => _config["WeatherApi:ApiKey"]!;

    public async Task<CurrentWeatherDto> GetCurrentWeatherAsync(string query, CancellationToken ct)
    {
        if (!HasRealApiKey)
        {
            _logger.LogWarning("No valid WeatherAPI key configured; returning demo weather data for query '{Query}'.", query);
            return GetMockCurrentWeather(query);
        }

        var url = $"current.json?key={ApiKey}&q={Uri.EscapeDataString(query)}&aqi=no";
        var raw = await SendAsync<WeatherApiCurrentResponse>(url, ct);

        return new CurrentWeatherDto(
            Location: MapLocation(raw.Location),
            TempC: raw.Current.Temp_c,
            FeelsLikeC: raw.Current.Feelslike_c,
            ConditionText: raw.Current.Condition.Text,
            ConditionIcon: NormalizeIconUrl(raw.Current.Condition.Icon),
            WindKph: raw.Current.Wind_kph,
            Humidity: raw.Current.Humidity,
            UvIndex: raw.Current.Uv,
            LastUpdated: raw.Current.Last_updated
        );
    }

    public async Task<ForecastResponseDto> GetForecastAsync(string query, int days, CancellationToken ct)
    {
        if (!HasRealApiKey)
        {
            _logger.LogWarning("No valid WeatherAPI key configured; returning demo forecast data for query '{Query}'.", query);
            return GetMockForecast(query, days);
        }

        // WeatherAPI.com free tier supports up to 3 forecast days; clamp defensively.
        var clampedDays = Math.Clamp(days, 1, 3);
        var url = $"forecast.json?key={ApiKey}&q={Uri.EscapeDataString(query)}&days={clampedDays}&aqi=no&alerts=no";
        var raw = await SendAsync<WeatherApiForecastResponse>(url, ct);

        var dayDtos = raw.Forecast.Forecastday.Select(d => new ForecastDayDto(
            Date: d.Date,
            MaxTempC: d.Day.Maxtemp_c,
            MinTempC: d.Day.Mintemp_c,
            AvgTempC: d.Day.Avgtemp_c,
            ConditionText: d.Day.Condition.Text,
            ConditionIcon: NormalizeIconUrl(d.Day.Condition.Icon),
            ChanceOfRain: d.Day.Daily_chance_of_rain
        )).ToList();

        return new ForecastResponseDto(MapLocation(raw.Location), dayDtos);
    }

    public async Task<List<SearchResultDto>> SearchLocationsAsync(string query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
            return new List<SearchResultDto>();

        if (!HasRealApiKey)
        {
            _logger.LogWarning("No valid WeatherAPI key configured; returning demo search results for query '{Query}'.", query);
            return GetMockSearch(query);
        }

        var url = $"search.json?key={ApiKey}&q={Uri.EscapeDataString(query)}";
        var raw = await SendAsync<List<WeatherApiSearchResult>>(url, ct);

        return raw.Select(r => new SearchResultDto(r.Id, r.Name, r.Region, r.Country, r.Lat, r.Lon)).ToList();
    }

    private static LocationDto MapLocation(WeatherApiLocation l) =>
        new(l.Name, l.Region, l.Country, l.Lat, l.Lon, l.Localtime);

    private static CurrentWeatherDto GetMockCurrentWeather(string query)
    {
        return new CurrentWeatherDto(
            Location: new LocationDto(query, "Demo Region", "Demo Country", 12.34, 56.78, DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm")),
            TempC: 26.5,
            FeelsLikeC: 27.0,
            ConditionText: "Partly cloudy",
            ConditionIcon: "https://cdn.weatherapi.com/weather/64x64/day/116.png",
            WindKph: 15.2,
            Humidity: 68,
            UvIndex: 5.0,
            LastUpdated: DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm")
        );
    }

    private static ForecastResponseDto GetMockForecast(string query, int days)
    {
        var dayCount = Math.Clamp(days, 1, 3);
        var now = DateTime.UtcNow.Date;
        var forecastDays = Enumerable.Range(0, dayCount).Select(offset =>
        {
            var date = now.AddDays(offset).ToString("yyyy-MM-dd");
            return new ForecastDayDto(
                Date: date,
                MaxTempC: 28.0 + offset,
                MinTempC: 20.0 + offset,
                AvgTempC: 24.0 + offset,
                ConditionText: offset % 2 == 0 ? "Sunny" : "Light rain",
                ConditionIcon: offset % 2 == 0
                    ? "https://cdn.weatherapi.com/weather/64x64/day/113.png"
                    : "https://cdn.weatherapi.com/weather/64x64/day/296.png",
                ChanceOfRain: offset % 2 == 0 ? 10 : 55
            );
        }).ToList();

        return new ForecastResponseDto(
            new LocationDto(query, "Demo Region", "Demo Country", 12.34, 56.78, now.ToString("yyyy-MM-dd HH:mm")),
            forecastDays
        );
    }

    private static List<SearchResultDto> GetMockSearch(string query)
    {
        return new List<SearchResultDto>
        {
            new(1, query, "Demo Region", "Demo Country", 12.34, 56.78),
            new(2, $"{query} City", "Demo Region", "Demo Country", 13.21, 65.43)
        };
    }

    private static string NormalizeIconUrl(string icon) =>
        icon.StartsWith("//") ? $"https:{icon}" : icon;

    /// <summary>
    /// Sends a GET request to WeatherAPI.com and deserializes the response.
    /// Translates HTTP-level and WeatherAPI-level errors into WeatherApiException
    /// so the global exception middleware can produce a consistent error contract.
    /// </summary>
    private async Task<T> SendAsync<T>(string relativeUrl, CancellationToken ct)
    {
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(relativeUrl, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error calling WeatherAPI.com");
            throw new WeatherApiException(502, "UPSTREAM_UNREACHABLE", "Could not reach the weather service.");
        }

        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            // WeatherAPI.com returns { "error": { "code": ..., "message": ... } } on failure
            string message = "Unknown error from weather service.";
            try
            {
                var errorEnvelope = JsonSerializer.Deserialize<WeatherApiErrorEnvelope>(body, _jsonOptions);
                if (errorEnvelope?.Error?.Message is { Length: > 0 } m)
                    message = m;
            }
            catch (JsonException)
            {
                // fall through with default message
            }

            var statusCode = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => 400,   // e.g. invalid city / malformed query
                HttpStatusCode.Unauthorized => 502,  // our API key issue - not the client's fault
                HttpStatusCode.Forbidden => 502,
                HttpStatusCode.TooManyRequests => 429,
                _ => 502
            };

            var errorCode = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => "INVALID_LOCATION",
                HttpStatusCode.Unauthorized => "INVALID_API_KEY",
                HttpStatusCode.Forbidden => "INVALID_API_KEY",
                HttpStatusCode.TooManyRequests => "RATE_LIMITED",
                _ => "UPSTREAM_ERROR"
            };

            _logger.LogWarning("WeatherAPI.com returned {Status}: {Message}", response.StatusCode, message);
            throw new WeatherApiException(statusCode, errorCode, message);
        }

        try
        {
            var result = JsonSerializer.Deserialize<T>(body, _jsonOptions);
            return result ?? throw new WeatherApiException(502, "UPSTREAM_ERROR", "Empty response from weather service.");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse WeatherAPI.com response");
            throw new WeatherApiException(502, "UPSTREAM_PARSE_ERROR", "Could not parse weather service response.");
        }
    }
}

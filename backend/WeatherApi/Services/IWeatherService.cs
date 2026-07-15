using WeatherApi.Models;

namespace WeatherApi.Services;

public interface IWeatherService
{
    Task<CurrentWeatherDto> GetCurrentWeatherAsync(string query, CancellationToken ct);
    Task<ForecastResponseDto> GetForecastAsync(string query, int days, CancellationToken ct);
    Task<List<SearchResultDto>> SearchLocationsAsync(string query, CancellationToken ct);
}

namespace WeatherApi.Services;

/// <summary>
/// Thrown when WeatherAPI.com returns an error (bad city, invalid key, rate limit, etc.)
/// Carries an HTTP status code so the global exception handler can translate it into
/// a consistent error response shape for the frontend.
/// </summary>
public class WeatherApiException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }

    public WeatherApiException(int statusCode, string errorCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

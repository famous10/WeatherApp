# Weather App — React + ASP.NET Core

A full-stack weather application. React (Vite) frontend, ASP.NET Core Web API
backend, consuming [WeatherAPI.com](https://www.weatherapi.com/docs/).

## Why a backend proxy instead of calling WeatherAPI.com directly from React?

- **API key security** — the WeatherAPI.com key never reaches the browser.
- **Contract stability** — the backend maps WeatherAPI.com's raw JSON into our
  own DTOs (`CurrentWeatherDto`, `ForecastResponseDto`, etc). If WeatherAPI.com
  changes their response shape, only the backend needs to change.
- **Consistent error handling** — every failure (invalid city, upstream
  timeout, rate limit) is normalized into one `{ code, message }` shape via
  global exception-handling middleware, so the frontend has exactly one error
  contract to handle.

## Project structure

```
backend/WeatherApi/
  Controllers/WeatherController.cs   # HTTP endpoints
  Services/WeatherService.cs         # Calls WeatherAPI.com, maps to DTOs
  Services/WeatherApiException.cs    # Custom exception carrying status/code
  Middleware/ExceptionHandlingMiddleware.cs
  Models/WeatherModels.cs            # Outbound DTOs + internal WeatherAPI DTOs
  Program.cs                         # DI, CORS, HttpClient, pipeline

frontend/src/
  components/SearchBar.jsx           # Debounced city autocomplete
  components/CurrentWeather.jsx
  components/Forecast.jsx
  components/ErrorMessage.jsx
  services/weatherApi.js             # Single fetch wrapper for the backend
  App.jsx
```

## API endpoints (backend)

| Method | Route                          | Description                        |
|--------|---------------------------------|-------------------------------------|
| GET    | `/api/v1/weather/current?q=X`   | Current weather for a city         |
| GET    | `/api/v1/weather/forecast?q=X&days=3` | N-day forecast (max 3 on free tier) |
| GET    | `/api/v1/weather/search?q=X`    | City autocomplete/search           |

Errors return `{ "code": "...", "message": "..." }` with an appropriate HTTP
status (400 for bad input like an unknown city, 429 for rate limiting, 502 for
upstream failures, 500 for unexpected errors).

## Setup

### 1. Get a WeatherAPI.com key
Sign up free at https://www.weatherapi.com/ and grab your API key.

### 2. Backend
```bash
cd backend/WeatherApi
# Put your real key in appsettings.json under WeatherApi:ApiKey
# or set WeatherApi__ApiKey as an environment variable.
dotnet restore
dotnet run
# API runs on http://localhost:5000 (adjust launch settings if needed)
```

### 3. Frontend
```bash
cd frontend
npm install
npm run dev
# App runs on http://localhost:5173
```

Make sure `Cors:AllowedOrigin` in `appsettings.json` matches the frontend URL,
and `BASE_URL` in `frontend/src/services/weatherApi.js` matches the backend URL.

## Possible extensions (good to mention in interview if asked "what would you add next")
- Cache responses server-side (e.g. `IMemoryCache`) to reduce WeatherAPI.com
  calls for repeated searches within a short window.
- Add unit tests for `WeatherService` mapping logic and the exception middleware.
- Add a "favorite cities" feature backed by a small DB table (EF Core would
  fit naturally here for CRUD, matching how I've used it in past projects).
- Rate-limit our own API to protect the WeatherAPI.com quota.

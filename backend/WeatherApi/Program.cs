using WeatherApi.Middleware;
using WeatherApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

// We can run with an unset API key in demo mode. If a real key is configured,
// the service will call WeatherAPI.com; otherwise it will return mock weather data.
// This is useful for local demos or interview setups when the key is not available.

// --- Services ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    var baseUrl = builder.Configuration["WeatherApi:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl! + "/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// --- Middleware pipeline (order matters) ---
app.UseMiddleware<ExceptionHandlingMiddleware>(); // catch errors first, before anything else can throw
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();

using System.Text.Json;
using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services;

public class OpenWeatherMapService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public OpenWeatherMapService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<double> GetCurrentTemperatureAsync()
    {
        var apiKey = _configuration["WeatherSettings:ApiKey"];
        var city = _configuration["WeatherSettings:City"];

        var url =
            $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

        var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var weather =
            JsonSerializer.Deserialize<WeatherResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        return weather?.Main.Temp ?? 0;
    }
}
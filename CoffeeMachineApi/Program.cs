using CoffeeMachineApi.Models;
using CoffeeMachineApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();


builder.Services.AddSingleton<IBrewCounterService, BrewCounterService>();
builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddHttpClient<IWeatherService, OpenWeatherMapService>();

var app = builder.Build();

app.MapControllers();

app.Run();


public partial class Program { }
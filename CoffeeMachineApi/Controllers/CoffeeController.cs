using CoffeeMachineApi.Models;
using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineApi.Controllers;

[ApiController]
[Route("brew-coffee")]
public class CoffeeController : ControllerBase
{
    private readonly IBrewCounterService _counterService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IWeatherService _weatherService;

    public CoffeeController(
        IBrewCounterService counterService,
        IDateTimeProvider dateTimeProvider,
        IWeatherService weatherService)
    {
        _counterService = counterService;
        _dateTimeProvider = dateTimeProvider;
        _weatherService = weatherService;
    }

    [HttpGet("/brew-coffee")]
    public IActionResult BrewCoffee()
    {
        var now = _dateTimeProvider.Now;

        // April 1st => 418 I'm a teapot
        if (now.Month == 4 && now.Day == 1)
        {
            return StatusCode(StatusCodes.Status418ImATeapot);
        }

        var requestCount = _counterService.IncrementAndGet();

        // Every 5th request => 503 Service Unavailable
        if (requestCount % 5 == 0)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }


        var response = new BrewCoffeeResponse
        {
            Message = "Your piping hot coffee is ready",
            Prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
        };

        return Ok(response);
    }
}
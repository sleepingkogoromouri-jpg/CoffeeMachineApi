using CoffeeMachineApi.Services;

namespace CoffeeMachineApi.Tests;

public class FakeDateTimeProvider : IDateTimeProvider
{
    private readonly DateTimeOffset _date;

    public FakeDateTimeProvider(DateTimeOffset date)
    {
        _date = date;
    }

    public DateTimeOffset Now => _date;
}
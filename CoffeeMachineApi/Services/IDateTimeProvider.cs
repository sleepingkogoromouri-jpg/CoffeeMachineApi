namespace CoffeeMachineApi.Services;

public interface IDateTimeProvider
{
    DateTimeOffset Now { get; }
}
using System.Threading;

namespace CoffeeMachineApi.Services;

public class BrewCounterService : IBrewCounterService
{
    private int _counter = 0;

    public int IncrementAndGet()
    {
        return Interlocked.Increment(ref _counter);
    }
}
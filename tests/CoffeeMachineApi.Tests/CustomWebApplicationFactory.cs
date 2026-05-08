using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachineApi.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly DateTimeOffset _date;

    public CustomWebApplicationFactory(DateTimeOffset date)
    {
        _date = date;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IDateTimeProvider));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddSingleton<IDateTimeProvider>(
                new FakeDateTimeProvider(_date));
        });
    }
}
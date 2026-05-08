using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CoffeeMachineApi.Tests;

public class BrewCoffeeEndpointTests
{
    [Fact]
    public async Task FirstRequest_Returns200Ok()
    {
        var factory = new WebApplicationFactory<Program>();

        var client = factory.CreateClient();

        var response = await client.GetAsync("/brew-coffee");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ResponseContainsCoffeeMessage()
    {
        var factory = new WebApplicationFactory<Program>();

        var client = factory.CreateClient();

        var response = await client.GetAsync("/brew-coffee");

        var content = await response.Content.ReadAsStringAsync();

        content.Should().Contain("Your piping hot coffee is ready");
    }

    [Fact]
    public async Task FifthRequest_Returns503()
    {
        var factory = new WebApplicationFactory<Program>();

        var client = factory.CreateClient();

        for (int i = 0; i < 4; i++)
        {
            await client.GetAsync("/brew-coffee");
        }

        var response = await client.GetAsync("/brew-coffee");

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task AprilFirst_Returns418()
    {
        var factory = new CustomWebApplicationFactory(
            new DateTimeOffset(2025, 4, 1, 10, 0, 0, TimeSpan.Zero));

        var client = factory.CreateClient();

        var response = await client.GetAsync("/brew-coffee");

        response.StatusCode.Should().Be((HttpStatusCode)418);
    }

    [Fact]
    public async Task AprilFirst_AlwaysReturns418()
    {
        var factory = new CustomWebApplicationFactory(
            new DateTimeOffset(2025, 4, 1, 10, 0, 0, TimeSpan.Zero));

        var client = factory.CreateClient();

        for (int i = 0; i < 5; i++)
        {
            var response = await client.GetAsync("/brew-coffee");

            response.StatusCode.Should().Be((HttpStatusCode)418);
        }
    }

    [Fact]
    public async Task ResponseContainsIso8601Timestamp()
    {
        var factory = new WebApplicationFactory<Program>();

        var client = factory.CreateClient();

        var response = await client.GetAsync("/brew-coffee");

        var content = await response.Content.ReadAsStringAsync();

        content.Should().Contain("T");
    }
}
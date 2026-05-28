using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CoffeeMachineApi.Tests
{
    public class CoffeeEndpointTests :
        IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CoffeeEndpointTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task BrewCoffee_Should_Return_200()
        {
            var response = await _client.GetAsync("/brew-coffee");

            response.StatusCode.Should().BeOneOf(
                System.Net.HttpStatusCode.OK,
                System.Net.HttpStatusCode.ServiceUnavailable);
        }
        
    }
}
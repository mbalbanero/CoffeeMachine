using CoffeeMachineApi.Services;
using FluentAssertions;

namespace CoffeeMachineApi.Tests
{
    public class CoffeeServiceTests
    {
        [Fact]
        public void Should_Return_503_On_Every_5th_Request()
        {
            var service = new CoffeeService();

            int status = 0;

            for (int i = 1; i <= 5; i++)
            {
                status = service.BrewCoffee().StatusCode;
            }

            status.Should().Be(503);
        }

        [Fact]
        public void Should_Return_200_For_Normal_Request()
        {
            var service = new CoffeeService();

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(200);
            result.Response.Should().NotBeNull();
        }
    }
}
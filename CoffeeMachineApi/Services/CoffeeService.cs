using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services
{
    public class CoffeeService : ICoffeeService
    {
        private static int _requestCount = 0;

        public (int StatusCode, CoffeeResponse? Response) BrewCoffee()
        {
            // April 1st check
            var now = DateTimeOffset.Now;

            if (now.Month == 4 && now.Day == 1)
            {
                return (418, null);
            }

            _requestCount++;

            // Every 5th request
            if (_requestCount % 5 == 0)
            {
                return (503, null);
            }

            var response = new CoffeeResponse
            {
                Message = "Your piping hot coffee is ready",
                Prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
            };

            return (200, response);
        }
    }
}
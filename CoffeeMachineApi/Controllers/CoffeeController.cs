using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoffeeController : ControllerBase
    {
        private readonly ICoffeeService _coffeeService;

        public CoffeeController(ICoffeeService coffeeService)
        {
            _coffeeService = coffeeService;
        }

        [HttpGet("/brew-coffee")]
        public IActionResult BrewCoffee()
        {
            var result = _coffeeService.BrewCoffee();

            return result.StatusCode switch
            {
                200 => Ok(result.Response),
                503 => StatusCode(503),
                418 => StatusCode(418),
                _ => StatusCode(500)
            };
        }
    }
}
using IPS.Models;
using Microsoft.AspNetCore.Mvc;

namespace IPS.Controllers;

[ApiController]
[Route("api/products")]
public class TestController: ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new[]
    {
        new { id = 1, name = "Book", price = 49m },
        new { id = 2, name = "Pen",  price = 5m  }
    });
    
}
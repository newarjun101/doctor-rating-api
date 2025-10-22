
namespace DoctorRatingSystem.API.Controllers;

using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hello World from DoctorRatingSystem.API!");
    }


    [HttpGet("welcome")]
    public IActionResult Welcome()
    {
        return Ok("Welcome to DoctorRatingSystem.API!");
    }
}
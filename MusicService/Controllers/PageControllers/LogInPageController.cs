using Microsoft.AspNetCore.Mvc;

namespace MusicService.Controllers.PageControllers
{
    [ApiController]
    [Route("/login")]
    public class LogInPageController : ControllerBase
    {
        [HttpGet]
        public IActionResult LogInPage()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logIn.html");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Log in page not found.");
            }

            return PhysicalFile(filePath, "text/html");
        }
    }
}

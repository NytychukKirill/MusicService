using Microsoft.AspNetCore.Mvc;

namespace MusicService.Controllers.PageControllers
{
    [ApiController]
    [Route("/signup")]
    public class SingUpPageController : ControllerBase
    {
        [HttpGet]
        public IActionResult SingUpPage()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "signUp.html");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Sign up page not found.");
            }

            return PhysicalFile(filePath, "text/html");
        }
    }
}

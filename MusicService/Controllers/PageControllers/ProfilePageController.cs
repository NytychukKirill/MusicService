using Microsoft.AspNetCore.Mvc;

namespace MusicService.Controllers.PageControllers
{
    [ApiController]
    [Route("/profile")]
    public class ProfilePageController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult ProfilePage(string id)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "profile.html");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Profile page not found.");
            }

            return PhysicalFile(filePath, "text/html");
        }
    }
}

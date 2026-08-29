using Microsoft.AspNetCore.Mvc;

namespace MusicService.Controllers.PageControllers
{
    [ApiController]
    [Route("/")]
    public class MainPageController : ControllerBase
    {
        [HttpGet]
        public IActionResult MainPage()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");

            if(!System.IO.File.Exists(filePath))
            {
                return NotFound("Main page not found.");
            }

            return PhysicalFile(filePath, "text/html");
        }  
    }
}

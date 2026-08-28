using Microsoft.AspNetCore.Mvc;
using MediatR;
using MusicService.Commands;

namespace MusicService.Controllers.UserControllers
{
    [ApiController]
    [Route("/login")]
    public class LogInUser : ControllerBase
    {
        private readonly IMediator mediator;

        public LogInUser(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserQuery query)
        {
            var token = await mediator.Send(query);
           
            if (token == null)
            {
                return Unauthorized(new { message = "Невірний email або пароль." });
            }
            return Ok(new { message = "Вхід успішний." });
        }
    }
}

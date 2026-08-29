using Microsoft.AspNetCore.Mvc;
using MediatR;
using MusicService.Commands;

namespace MusicService.Controllers.LogInAndSingUp
{
    [ApiController]
    [Route("/login")]
    public class LogIn : ControllerBase
    {
        private readonly IMediator mediator;

        public LogIn(IMediator mediator)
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
            return Ok(new { message = "Вхід успішний.", token = token });
        }
    }
}

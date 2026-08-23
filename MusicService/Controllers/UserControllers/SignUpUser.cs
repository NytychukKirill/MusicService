using Microsoft.AspNetCore.Mvc;
using MediatR;
using MusicService.Commands;

namespace MusicService.Controllers.UserControllers
{
    [ApiController]
    [Route("/signup")]
    public class SignUpUser : ControllerBase
    {
        private readonly IMediator mediator;

        public SignUpUser(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserCommand command)
        {
            var result = await mediator.Send(command);
            if(!result)
            {
                return BadRequest(new { massege = "Користувач з таким email вже існує." });
            }
           
            return Ok(new { message = "Реєстрація успішна." });
        }
    }
}

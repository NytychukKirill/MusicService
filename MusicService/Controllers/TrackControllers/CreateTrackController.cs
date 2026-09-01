using Microsoft.AspNetCore.Mvc;
using MediatR;
using MusicService.Commands;

namespace MusicService.Controllers.TrackControllers
{
    [ApiController]
    [Route("/track")]
    public class CreateTrackController : ControllerBase
    {
        private readonly IMediator mediator;
        public CreateTrackController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> UploadTrack([FromForm] UploadTrackCommand command)
        {
            if(command.AudioFile == null || command.AudioFile.Length == 0)
            {
                return BadRequest( new { message = "Файл не обрано або він порожній." } );
            }

            try
            {
                var trackId = await mediator.Send(command);
                return Ok(new { message = "Трек успішно завантажено.", trackId = trackId });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Помилка сервера:", details = ex.Message });
            }
        }
    }
}

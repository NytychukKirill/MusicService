using MediatR;

namespace MusicService.Commands
{
    public class LoginUserQuery : IRequest<string?>
    {
        public string UserEmail { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
    }
}

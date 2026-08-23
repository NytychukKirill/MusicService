using MediatR;

namespace MusicService.Commands
{
    public class RegisterUserCommand : IRequest<bool>
    {
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
    }
}

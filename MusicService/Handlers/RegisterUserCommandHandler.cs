using MediatR;
using MusicService.Commands;
using MusicService.Data;
using MusicService.Models;
using Microsoft.EntityFrameworkCore;

namespace MusicService.Handlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, bool>
    {
        private readonly AppDbContext context;

        public RegisterUserCommandHandler(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            bool emailExists = await context.Users.
                AnyAsync(u => u.UserEmail == request.UserEmail, cancellationToken);
            if (emailExists)
            {
                return false;
            }

            var newUser = new User
            {
                UserName = request.UserName,
                UserEmail = request.UserEmail,
                UserPassword = BCrypt.Net.BCrypt.HashPassword(request.UserPassword)
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

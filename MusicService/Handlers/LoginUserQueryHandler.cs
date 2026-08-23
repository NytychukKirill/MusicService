using MediatR;
using MusicService.Commands;
using MusicService.Data;
using Microsoft.EntityFrameworkCore;

namespace MusicService.Handlers
{
    public class LoginUserQueryHandler : IRequestHandler<LoginUserQuery, string?>
    {
        private readonly AppDbContext context;
        public LoginUserQueryHandler(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<string?> Handle(LoginUserQuery request, CancellationToken cancellationToken)
        {
            var user = await context.Users
                    .SingleOrDefaultAsync(u => u.UserEmail == request.UserEmail, cancellationToken);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.UserPassword, user.UserPassword))
            {
                return null;
            }

            return "Вхід успішний";
        }
    }
}

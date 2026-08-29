using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicService.Data;
using System.Security.Claims;

namespace MusicService.Controllers.Profile
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class GetProfileController : ControllerBase
    {
        private readonly AppDbContext context;

        public GetProfileController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfile(string userId)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if(currentUserId == userId)
            {
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

                return Ok(new 
                { 
                    IsOwner = true,
                    User = new
                    {
                        Id = currentUserId,
                        Name = userName,
                        Email = userEmail
                    }    
                });
            }
            if(!Guid.TryParse(userId, out var parsedUserId))
            {
                return BadRequest(new { message = "Невірний формат ID користувача" });
            }

            var targetUser = await context.Users.FindAsync(parsedUserId);

            if(targetUser == null)
            {
                return NotFound(new { message = $"Профіль користувача з ID: {userId} не знайдено" });
            }

            return Ok(new 
            { 
                IsOwner = false,
                User = new
                {
                    Id = targetUser.Id.ToString(),
                    Name = targetUser.UserName                
                }
            });
        }
    }
}

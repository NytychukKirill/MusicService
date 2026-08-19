using System.ComponentModel.DataAnnotations;

namespace MusicService.Models
{
    public class User
    {
        public User()
        {
            
        }

        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "User name is required.")]
        [MinLength(4, ErrorMessage = "User name must be at least 4 characters long.")]
        [MaxLength(30, ErrorMessage = "User name cannot exceed 30 characters.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(250, ErrorMessage = "Email cannot exceed 250 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string UserEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [MaxLength(100, ErrorMessage = "Password cannot exceed 100 characters.")]
        public string UserPassword { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        public ICollection<Track> LikedTracks { get; set; } = new List<Track>();
    }
}

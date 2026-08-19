using System.ComponentModel.DataAnnotations;

namespace MusicService.Models
{
    public class Track
    {
        public Track()
        {
            
        }

        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Track title is required.")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Duration must be a positive integer.")]
        public int DurationSeconds { get; set; }

        [Required(ErrorMessage = "Audio file URL is required.")]
        public string AudioFileUrl { get; set; } = string.Empty;

        public Guid AlbumId { get; set; }
        public Album? Album { get; set; }

        public ICollection<User> LikedByUsers { get; set; } = new List<User>();
    }
}

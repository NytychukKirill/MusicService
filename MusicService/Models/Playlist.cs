using System.ComponentModel.DataAnnotations;

namespace MusicService.Models
{
    public class Playlist
    {
        public Playlist()
        {
            
        }

        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Playlist title is required.")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}

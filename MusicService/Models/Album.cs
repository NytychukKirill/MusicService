using System.ComponentModel.DataAnnotations;

namespace MusicService.Models
{
    public class Album
    {
        public Album()
        {
            
        }

        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Album title is required.")]
        [MaxLength(50, ErrorMessage = "Title cannot exceed 50 characters.")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Release year is required.")]
        [Range(1900, 2100, ErrorMessage = "Release year must be between 1900 and 2100.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Cover image URL is required.")]
        public string CoverImageUrl { get; set; } = string.Empty;

        public Guid ArtistId { get; set; }
        public Artist Artist { get; set; } = null!;

        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}

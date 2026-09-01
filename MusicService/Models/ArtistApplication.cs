using System.ComponentModel.DataAnnotations;
using MusicService.Enum;
namespace MusicService.Models
{
    public class ArtistApplication
    {
        public Guid Id {  get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        [Required(ErrorMessage = "Вкажіть бажаний псевдонім")]
        [MaxLength(50, ErrorMessage = "Псевдонім не може перевищувати 50 символів")]
        public string DesiredStageName { get; set; } = null!;

        [MaxLength(500, ErrorMessage = "Біографія не може перевищувати 500 символів")]
        public string? Bio { get; set; }
        public string ImageUrl { get; set; } = null!;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

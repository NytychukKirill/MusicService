using MediatR;

namespace MusicService.Commands
{
    public class UploadTrackCommand : IRequest<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public int DurationSeconds { get; set; }
        public Guid ArtistId { get; set; }
        public Guid AlbumId { get; set; }

        public IFormFile AudioFile { get; set; } = null!;
    }
}

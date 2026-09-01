using MediatR;
using MusicService.Commands;
using MusicService.Data;
using MusicService.Models;
using MusicService.Services;

namespace MusicService.Handlers
{
    public class UploadTrackCommandHandler : IRequestHandler<UploadTrackCommand, Guid>
    {
        private readonly AppDbContext context;
        private readonly FileStorageService fileStorage;

        public UploadTrackCommandHandler(AppDbContext context, FileStorageService fileStorage)
        {
            this.context = context;
            this.fileStorage = fileStorage;
        }

        public async Task<Guid> Handle(UploadTrackCommand request, CancellationToken cancellationToken)
        {
            var extension = Path.GetExtension(request.AudioFile.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            using var stream = request.AudioFile.OpenReadStream();
            string fileUrl = await fileStorage.UploadFileAsync(
                stream, 
                uniqueFileName,
                request.AudioFile.ContentType
            );

            var track = new Track
            {
                Title = request.Title,
                DurationSeconds = request.DurationSeconds,
                ArtistId = request.ArtistId,
                AlbumId = request.AlbumId,
                AudioFileUrl = fileUrl
            };

            context.Tracks.Add(track);
            await context.SaveChangesAsync(cancellationToken);

            return track.Id;
        }
    }
}

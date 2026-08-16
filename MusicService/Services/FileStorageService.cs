using Minio;
using Minio.DataModel.Args;

namespace MusicService.Services
{
    public class FileStorageService
    {
        public readonly IMinioClient minioClient;
        private readonly string bucketName;

        public FileStorageService(IMinioClient minioClient, IConfiguration configuration)
        {
            this.minioClient = minioClient;
            this.bucketName = configuration["Minio:BucketName"] ?? "music-streaming";
        }

        public async Task EnsureBucketExistsAsync()
        {
            var bucketExistsArgs = new BucketExistsArgs().WithBucket(bucketName);
            var found = await minioClient.BucketExistsAsync(bucketExistsArgs);

            if (!found)
            {
                var makeBucketArgs = new MakeBucketArgs().WithBucket(bucketName);
                await minioClient.MakeBucketAsync(makeBucketArgs);
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            await EnsureBucketExistsAsync();

            var putObjectArgs = new PutObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            await minioClient.PutObjectAsync(putObjectArgs);

            return $"{bucketName}/{fileName}";
        }
    }
}

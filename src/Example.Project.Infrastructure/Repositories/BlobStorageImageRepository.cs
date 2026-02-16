using Azure.Storage.Blobs;
using Example.Project.Core.Data;
using Example.Project.Core.Entities;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace Example.Project.Infrastructure.Repositories
{

    public class BlobStorageImageRepository : IImageRepository
    {
        private readonly BlobContainerClient _rawImageContainerClient;
        private readonly BlobContainerClient _processedImageContainerClient;
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly ILogger<BlobStorageImageRepository> _logger;

        public BlobStorageImageRepository(BlobContainerClient rawImageContainerClient, BlobContainerClient processedImageContainerClient,
            ILogger<BlobStorageImageRepository> logger)
        {
            _rawImageContainerClient = rawImageContainerClient;
            _processedImageContainerClient = processedImageContainerClient;
            _logger = logger;

            _retryPolicy = Policy
                .Handle<Exception>() // Handle transient exceptions
                .WaitAndRetryAsync(3, retryAttempt
                    => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))); // 2, 4, 8 seconds
        }

        public async Task<string> UploadImageAsync(Stream imageStream, string fileName)
        {
            _logger.LogDebug("Starting image upload for file: {FileName}", fileName);

            if (imageStream == null || imageStream.Length == 0)
            {
                throw new ArgumentException("Image stream cannot be null or empty.", nameof(imageStream));
            }

            var blobClient = await _retryPolicy.ExecuteAsync(() =>
                Task.FromResult(_processedImageContainerClient.GetBlobClient(fileName)));

            _logger.LogDebug("Blob client obtained for file: {FileName}", fileName);

            var imageUrl = await _retryPolicy.ExecuteAsync(async () =>
            {
                imageStream.Position = 0;
                await blobClient.UploadAsync(imageStream, overwrite: true);
                return blobClient.Uri.ToString();
            });
            
            return imageUrl;
        }

        public async Task<Stream> DownloadImageAsync(string blobName)
        {
            _logger.LogDebug("Starting image download for blob: {BlobName}", blobName);

            if (string.IsNullOrEmpty(blobName))
            {
                throw new ArgumentException("Blob name cannot be null or empty.", nameof(blobName));
            }

            var blobClient = await _retryPolicy.ExecuteAsync(() =>
                Task.FromResult(_rawImageContainerClient.GetBlobClient(blobName)));

            _logger.LogDebug("Blob client obtained for blob: {BlobName}", blobName);

            var imageStream = await _retryPolicy.ExecuteAsync(async () =>
            {
                if (!await blobClient.ExistsAsync())
                {
                    throw new FileNotFoundException($"Blob '{blobName}' does not exist in the container.");
                }

                var memoryStream = new MemoryStream();
                await blobClient.DownloadToAsync(memoryStream);
                memoryStream.Position = 0;

                return memoryStream;
            });

            _logger.LogDebug("Image successfully downloaded for blob: {BlobName}", blobName);

            return imageStream;
        }

        public async Task<ImageProperties> GetImagePropertiesAsync(string fileName)
        {
            _logger.LogDebug("Fetching image properties for file: {FileName}", fileName);

            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentException("File name cannot be null or empty.", nameof(fileName));
            }

            var blobClient = await _retryPolicy.ExecuteAsync(() =>
                Task.FromResult(_rawImageContainerClient.GetBlobClient(fileName)));

            _logger.LogDebug("Blob client obtained for file: {FileName}", fileName);

            var imageProperties = await _retryPolicy.ExecuteAsync(async () =>
            {
                if (!await blobClient.ExistsAsync())
                {
                    throw new FileNotFoundException($"Blob '{fileName}' does not exist in the container.");
                }

                var properties = await blobClient.GetPropertiesAsync();
                return new ImageProperties(
                    contentLength: properties.Value.ContentLength,
                    contentType: properties.Value.ContentType,
                    lastModified: properties.Value.LastModified
                );
            });

            _logger.LogDebug("Image properties successfully fetched for file: {FileName}", fileName);

            return imageProperties;
        }
    }
}
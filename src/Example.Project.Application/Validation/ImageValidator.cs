using Example.Project.Application.Services;
using Example.Project.Core.Data;
using Microsoft.Extensions.Logging;

namespace Example.Project.Application.Validation
{
    public class ImageValidator : IAsyncValidator<string>
    {
        private readonly ILogger<ImageValidator> _logger;
        private const long MaxImageSizeBytes = 100 * 1024 * 1024; // 100MB
        private static readonly string[] AllowedMimeTypes = {"image/png", "image/jpeg", "image/bmp"};

        private readonly IImageService _imageService;
        private readonly IImageRepository _repository;

        public ImageValidator(IImageService imageService, IImageRepository repository)
        {
            _imageService = imageService;
            _repository = repository;
        }

        public async Task<ValidationResult> ValidateAsync(string imageUrl)
        {
            try
            {
                //Accept posts without image urls defined
                //added for non-functional requirement - API response <50ms excluding image download/upload
                if(string.IsNullOrWhiteSpace(imageUrl))
                    return ValidationResult.Valid(imageUrl);
                
                var fileName = GetFileNameFromUrl(imageUrl);
                
                var properties = await _repository.GetImagePropertiesAsync(fileName);
                
                var contentLength = properties.ContentLength;
                if (contentLength > MaxImageSizeBytes)
                {
                    return ValidationResult.Invalid($"Image size exceeds the 100MB limit. Actual size: {contentLength / (1024 * 1024)}MB.");
                }
                
                if (!IsValidFormat(properties.ContentType))
                {
                    return ValidationResult.Invalid($"Unsupported image format. Allowed formats are: {string.Join(", ", AllowedMimeTypes)}.");
                }
                
                var imageStream = await _imageService.DownloadImageAsync(fileName);
                
                var newFileName = Guid.NewGuid() + ".jpg";
                var processedImageUrl = await _imageService.ProcessAndUploadImageAsync(imageStream, newFileName);

                return ValidationResult.Valid(processedImageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred while processing the image. {ExMessage}", ex.Message);
                return ValidationResult.Invalid($"An error occurred while processing the image.");
            }
        }

        private bool IsValidFormat(string contentType)
        {
            return contentType != null && AllowedMimeTypes.Contains(contentType);
        }

        private string GetFileNameFromUrl(string imageUrl)
        {
            var uri = new Uri(imageUrl);
            return uri.Segments.Last();
        }
    }
}
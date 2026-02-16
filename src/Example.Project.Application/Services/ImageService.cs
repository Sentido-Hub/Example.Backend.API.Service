using Example.Project.Core.Data;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace Example.Project.Application.Services
{
    public class ImageService(IImageRepository repository, ILogger<ImageService> logger) : IImageService
    {
        private const int TargetWidth = 600;
        private const int TargetHeight = 600;

        public async Task<string> ProcessAndUploadImageAsync(Stream imageStream, string fileName)
        {
            logger.LogDebug("Starting image processing and upload for file: {FileName}", fileName);

            using var skiaImage = SKBitmap.Decode(imageStream);
            if (skiaImage == null)
            {
                throw new Exception("Failed to decode the image. It might be corrupted or in an unsupported format.");
            }

            logger.LogDebug("Image decoded successfully for file: {FileName}", fileName);

            using var processedImageStream = ResizeAndConvert(skiaImage);
            logger.LogDebug("Image resized and converted successfully for file: {FileName}", fileName);

            var imageUrl = await repository.UploadImageAsync(processedImageStream, fileName);
            logger.LogDebug("Image uploaded successfully to URL: {ImageUrl}", imageUrl);

            return imageUrl;
        }

        public async Task<Stream> DownloadImageAsync(string blobName)
        {
            logger.LogDebug("Starting download for blob: {BlobName}", blobName);
            var imageStream = await repository.DownloadImageAsync(blobName);
            logger.LogDebug("Download completed for blob: {BlobName}", blobName);
            return imageStream;
        }

        public MemoryStream ResizeAndConvert(SKBitmap skiaImage)
        {
            logger.LogDebug("Starting image resize and conversion");

            float originalAspectRatio = (float) skiaImage.Width / skiaImage.Height;
            float targetAspectRatio = (float) TargetWidth / TargetHeight;

            // Determine new width and height while maintaining aspect ratio
            int newWidth, newHeight;
            if (originalAspectRatio > targetAspectRatio)
            {
                // Image is wider than the target aspect ratio
                newWidth = TargetWidth;
                newHeight = (int) (TargetWidth / originalAspectRatio);
            }
            else
            {
                // Image is taller or equal in aspect ratio
                newWidth = (int) (TargetHeight * originalAspectRatio);
                newHeight = TargetHeight;
            }

            logger.LogDebug("Calculated new dimensions: {NewWidth}x{NewHeight}", newWidth, newHeight);

            using var resizedBitmap = skiaImage.Resize(new SKImageInfo(newWidth, newHeight), SKFilterQuality.High);
            if (resizedBitmap == null)
            {
                throw new Exception("Failed to resize the image.");
            }

            logger.LogDebug("Image resized successfully");

            using var canvasBitmap = new SKBitmap(TargetWidth, TargetHeight);
            using (var canvas = new SKCanvas(canvasBitmap))
            {
                canvas.Clear(SKColors.Black);

                // Center the resized image on the canvas
                int offsetX = (TargetWidth - newWidth) / 2;
                int offsetY = (TargetHeight - newHeight) / 2;
                canvas.DrawBitmap(resizedBitmap, new SKRect(offsetX, offsetY, offsetX + newWidth, offsetY + newHeight));
            }

            logger.LogDebug("Image centered and drawn on canvas");

            // Convert the final canvas to a JPEG format
            using var finalImage = SKImage.FromBitmap(canvasBitmap);
            using var data = finalImage.Encode(SKEncodedImageFormat.Jpeg, 90);
            var memoryStream = new MemoryStream(data.ToArray());
            memoryStream.Position = 0;

            logger.LogDebug("Image converted to JPEG format successfully");

            return memoryStream;
        }
    }
}
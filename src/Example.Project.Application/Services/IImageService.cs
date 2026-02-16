using SkiaSharp;

namespace Example.Project.Application.Services
{
    public interface IImageService
    {
        Task<string> ProcessAndUploadImageAsync(Stream imageStream, string fileName);
        Task<Stream> DownloadImageAsync(string blobName);
        MemoryStream ResizeAndConvert(SKBitmap skiaImage);
    }
}
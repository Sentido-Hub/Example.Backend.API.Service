using Example.Project.Core.Entities;

namespace Example.Project.Core.Data
{
    public interface IImageRepository
    {
        Task<string> UploadImageAsync(Stream imageStream, string imageUrl);

        Task<Stream> DownloadImageAsync(string imageUrl);

        Task<ImageProperties> GetImagePropertiesAsync(string fileName);
    }
}
using Example.Project.Application.Services;
using Example.Project.Core.Data;
using Microsoft.Extensions.Logging;
using NSubstitute;
using SkiaSharp;
using Xunit;

namespace Example.Project.Application.Tests.Services
{
    public class ImageServiceTests
    {
        private readonly IImageRepository _mockRepository;
        private readonly ILogger<ImageService> _mockLogger;
        private readonly ImageService _imageService;
        private const int TargetWidth = 600;
        private const int TargetHeight = 600;

        public ImageServiceTests()
        {
            _mockRepository = Substitute.For<IImageRepository>();
            _mockLogger = Substitute.For<ILogger<ImageService>>();
            _imageService = new ImageService(_mockRepository, _mockLogger);
        }

        [Fact]
        public async Task ProcessAndUploadImageAsync_ShouldReturnImageUrl_WhenImageIsValid()
        {
            // Arrange
            var fileName = "test.jpg";
            var imageUrl = "http://example.com/image.jpg";

            using var validImageStream = CreateTestImageStream(SKEncodedImageFormat.Jpeg);

            _mockRepository.UploadImageAsync(Arg.Any<Stream>(), fileName).Returns(Task.FromResult(imageUrl));

            // Act
            var result = await _imageService.ProcessAndUploadImageAsync(validImageStream, fileName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(imageUrl, result);
            await _mockRepository.Received(1).UploadImageAsync(Arg.Any<Stream>(), fileName);
        }

        [Fact]
        public async Task ProcessAndUploadImageAsync_ShouldThrowException_WhenImageIsCorrupted()
        {
            // Arrange
            var fileName = "test.jpg";
            var corruptedStream = new MemoryStream(); // Empty stream simulating a corrupted image

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _imageService.ProcessAndUploadImageAsync(corruptedStream, fileName));
        }

        [Fact]
        public async Task DownloadImageAsync_ShouldReturnImageStream_WhenImageExists()
        {
            // Arrange
            var blobName = "test.jpg";
            var expectedStream = new MemoryStream();

            _mockRepository.DownloadImageAsync(blobName).Returns(Task.FromResult<Stream>(expectedStream));

            // Act
            var result = await _imageService.DownloadImageAsync(blobName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedStream, result);
            await _mockRepository.Received(1).DownloadImageAsync(blobName);
        }

        [Fact]
        public void ResizeAndConvert_ShouldReturnJpegStream()
        {
            // Arrange
            using var inputBitmap = new SKBitmap(1200, 800); // Original image: 3:2 aspect ratio
            var service = CreateImageService();

            // Act
            var result = service.ResizeAndConvert(inputBitmap);

            // Assert
            Assert.NotNull(result);
            AssertStreamIsJpeg(result);
        }

        [Fact]
        public void ResizeAndConvert_ShouldResizeWiderImage_Proportionally()
        {
            // Arrange
            using var inputBitmap = new SKBitmap(2000, 1000); // Original image: 2:1 aspect ratio (wider)
            var service = CreateImageService();

            // Act
            var result = service.ResizeAndConvert(inputBitmap);

            // Assert
            using var outputBitmap = DecodeJpeg(result);

            Assert.Equal(TargetWidth, outputBitmap.Width);
            Assert.Equal(TargetHeight, outputBitmap.Height);
        }

        [Fact]
        public void ResizeAndConvert_ShouldResizeTallerImage_Proportionally()
        {
            // Arrange
            using var inputBitmap = new SKBitmap(1000, 2000); // Original image: 1:2 aspect ratio (taller)
            var service = CreateImageService();

            // Act
            var result = service.ResizeAndConvert(inputBitmap);

            // Assert
            using var outputBitmap = DecodeJpeg(result);

            Assert.Equal(TargetWidth, outputBitmap.Width);
            Assert.Equal(TargetHeight, outputBitmap.Height);
        }

        [Fact]
        public void ResizeAndConvert_ShouldResizeSquareImage_Proportionally()
        {
            // Arrange
            using var inputBitmap = new SKBitmap(1000, 1000); // Original image: 1:1 aspect ratio
            var service = CreateImageService();

            // Act
            var result = service.ResizeAndConvert(inputBitmap);

            // Assert
            using var outputBitmap = DecodeJpeg(result);

            Assert.Equal(TargetWidth, outputBitmap.Width);
            Assert.Equal(TargetHeight, outputBitmap.Height);
        }

        [Fact]
        public void ResizeAndConvert_ShouldThrowException_WhenResizeFails()
        {
            // Arrange
            using var inputBitmap = new SKBitmap(0, 0); // Invalid bitmap
            var service = CreateImageService();

            // Act & Assert
            Assert.Throws<Exception>(() => service.ResizeAndConvert(inputBitmap));
        }

        private ImageService CreateImageService()
        {
            var mockRepository = Substitute.For<IImageRepository>();
            var mockLogger = Substitute.For<ILogger<ImageService>>();
            return new ImageService(mockRepository, mockLogger);
        }

        private void AssertStreamIsJpeg(Stream stream)
        {
            stream.Position = 0;
            using var bitmap = SKBitmap.Decode(stream);
            Assert.NotNull(bitmap);
        }

        private SKBitmap DecodeJpeg(Stream stream)
        {
            stream.Position = 0;
            return SKBitmap.Decode(stream) ?? throw new InvalidOperationException("Failed to decode JPEG stream.");
        }

        private Stream CreateTestImageStream(SKEncodedImageFormat format)
        {
            using var bitmap = new SKBitmap(100, 100);
            using var canvas = new SKCanvas(bitmap);
            canvas.Clear(SKColors.Red);

            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(format, 100); // Quality: 100%
            return new MemoryStream(data.ToArray());
        }
    }

}
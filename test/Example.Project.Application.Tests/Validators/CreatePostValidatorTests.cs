using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Xunit;

namespace Example.Project.Application.Tests.Validators
{

    public class CreatePostValidatorTests
    {
        private readonly CreatePostValidator _validator;

        public CreatePostValidatorTests()
        {
            _validator = new CreatePostValidator();
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenCaptionIsEmpty()
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                Caption = "",
                UserId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(createPostDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Caption is required.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenCaptionIsTooLong()
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                Caption = new string('a', 501), // 501 characters
                UserId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(createPostDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Caption should be 500 characters or less.", result.Response);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-guid")]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsInvalid(string invalidUserId)
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                Caption = "Valid Caption",
                UserId = invalidUserId
            };

            // Act
            var result = _validator.Validate(createPostDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsGuidEmpty()
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                Caption = "Valid Caption",
                UserId = Guid.Empty.ToString()
            };

            // Act
            var result = _validator.Validate(createPostDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnValid_WhenAllFieldsAreValid()
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                Caption = "Valid Caption",
                UserId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(createPostDto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Null(result.Response);
        }
    }

}
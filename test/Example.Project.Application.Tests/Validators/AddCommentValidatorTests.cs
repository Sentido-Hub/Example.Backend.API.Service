using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Xunit;

namespace Example.Project.Application.Tests.Validators
{
    public class AddCommentValidatorTests
    {
        private readonly AddCommentValidator _validator;

        public AddCommentValidatorTests()
        {
            _validator = new AddCommentValidator();
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenTextIsEmpty()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = "",
                UserId = Guid.NewGuid().ToString(),
                PostUserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Text is required.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenTextIsTooLong()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = new string('a', 501), // 501 characters
                UserId = Guid.NewGuid().ToString(),
                PostUserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Text should be 500 characters or less.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsInvalid()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = "Valid text",
                UserId = "invalid-guid",
                PostUserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenPostUserIdIsInvalid()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = "Valid text",
                UserId = Guid.NewGuid().ToString(),
                PostUserId = "invalid-guid",
                PostId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Post User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenPostIdIsInvalid()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = "Valid text",
                UserId = Guid.NewGuid().ToString(),
                PostUserId = Guid.NewGuid().ToString(),
                PostId = "invalid-guid"
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Post Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnValid_WhenAllFieldsAreValid()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                Text = "Valid text",
                UserId = Guid.NewGuid().ToString(),
                PostUserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(addCommentDto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Null(result.Response);
        }
    }

}
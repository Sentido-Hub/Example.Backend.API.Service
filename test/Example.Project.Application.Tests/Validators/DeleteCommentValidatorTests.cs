using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Xunit;

namespace Example.Project.Application.Tests.Validators
{
    public class DeleteCommentValidatorTests
    {
        private readonly DeleteCommentValidator _validator;

        public DeleteCommentValidatorTests()
        {
            _validator = new DeleteCommentValidator();
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-guid")]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsInvalid(string invalidUserId)
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = invalidUserId,
                PostId = Guid.NewGuid().ToString(),
                CommentId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-guid")]
        public void Validate_ShouldReturnInvalid_WhenPostIdIsInvalid(string invalidUserId)
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.NewGuid().ToString(),
                PostId = invalidUserId,
                CommentId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Post Id is invalid.", result.Response);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-guid")]
        public void Validate_ShouldReturnInvalid_WhenCommentIdIsInvalid(string invalidUserId)
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString(),
                CommentId = invalidUserId
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Comment Id is invalid.", result.Response);
        }
        
        [Fact]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsGuidEmpty()
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.Empty.ToString(),
                PostId = Guid.NewGuid().ToString(),
                CommentId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenPostIdIsGuidEmpty()
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.NewGuid().ToString(),
                PostId = Guid.Empty.ToString(),
                CommentId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Post Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenCommentIdIsGuidEmpty()
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString(),
                CommentId = Guid.Empty.ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("Comment Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnValid_WhenAllFieldsAreValid()
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                UserId = Guid.NewGuid().ToString(),
                PostId = Guid.NewGuid().ToString(),
                CommentId = Guid.NewGuid().ToString()
            };

            // Act
            var result = _validator.Validate(deleteCommentDto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Null(result.Response);
        }
    }
}
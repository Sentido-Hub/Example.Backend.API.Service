using Example.Project.Application.Validation;
using Xunit;

namespace Example.Project.Application.Tests.Validators
{
    public class RetrievePostsValidatorTests
    {
        private readonly RetrievePostsValidator _validator;

        public RetrievePostsValidatorTests()
        {
            _validator = new RetrievePostsValidator();
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-guid")]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsNotAGuid(string invalidUserId)
        {
            // Act
            var result = _validator.Validate(invalidUserId);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnInvalid_WhenUserIdIsGuidEmpty()
        {
            // Arrange
            var emptyGuidUserId = Guid.Empty.ToString();

            // Act
            var result = _validator.Validate(emptyGuidUserId);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal("User Id is invalid.", result.Response);
        }

        [Fact]
        public void Validate_ShouldReturnValid_WhenUserIdIsAValidGuid()
        {
            // Arrange
            var validUserId = Guid.NewGuid().ToString();

            // Act
            var result = _validator.Validate(validUserId);

            // Assert
            Assert.True(result.IsValid);
            Assert.Null(result.Response);
        }
    }

}
using Example.Project.Application.Services;
using Example.Project.Core.Data;
using Example.Project.Core.Entities;
using Example.Project.Shared.DTOs.Requests;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Example.Project.Application.Tests.Services
{
    public class PostServiceTests
    {
        private readonly IPostRepository _mockRepository;
        private readonly PostService _postService;
        private readonly ILogger<PostService> _mockLogger;

        public PostServiceTests()
        {
            _mockRepository = Substitute.For<IPostRepository>();
            _mockLogger = Substitute.For<ILogger<PostService>>();
            _postService = new PostService(_mockRepository, _mockLogger);
        }

        [Fact]
        public async Task CreatePostAsync_ShouldReturnPostResponseDto_WhenPostIsCreated()
        {
            // Arrange
            var createPostDto = new CreatePostDto
            {
                UserId = "user1",
                Caption = "Sample Caption",
                ImageUrl = "http://example.com/image.jpg"
            };

            var postEntity = new Post
            {
                Id = "post1",
                UserId = "user1",
                Caption = "Sample Caption",
                ImageUrl = "http://example.com/image.jpg",
                CommentCount = 0
            };

            _mockRepository.CreatePostAsync(Arg.Any<Post>()).Returns(Task.FromResult(postEntity));

            // Act
            var result = await _postService.CreatePostAsync(createPostDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(postEntity.Id, result.Id);
            Assert.Equal(postEntity.Caption, result.Caption);
            Assert.Equal(postEntity.ImageUrl, result.ImageUrl);
        }

        [Fact]
        public async Task GetPostAsync_ShouldReturnPostResponseDto_WhenPostExists()
        {
            // Arrange
            var postId = "post1";
            var userId = "user1";

            var postEntity = new Post
            {
                Id = postId,
                UserId = userId,
                Caption = "Sample Caption",
                ImageUrl = "http://example.com/image.jpg",
                CommentCount = 2
            };

            _mockRepository.GetPostAsync(postId, userId).Returns(Task.FromResult<Post?>(postEntity));

            // Act
            var result = await _postService.GetPostAsync(postId, userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(postId, result.Id);
            Assert.Equal(userId, result.UserId);
        }

        [Fact]
        public async Task GetPostAsync_ShouldReturnNull_WhenPostDoesNotExist()
        {
            // Arrange
            var postId = "post1";
            var userId = "user1";

            _mockRepository.GetPostAsync(postId, userId).Returns(Task.FromResult<Post?>(null));

            // Act
            var result = await _postService.GetPostAsync(postId, userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllPostsAsync_ShouldReturnPostsSortedByCommentCountDescending()
        {
            // Arrange
            var posts = new List<Post>
            {
                new Post {Id = "post1", UserId = "user1", Caption = "Caption 1", CommentCount = 10},
                new Post {Id = "post2", UserId = "user2", Caption = "Caption 2", CommentCount = 5},
                new Post {Id = "post3", UserId = "user3", Caption = "Caption 3", CommentCount = 15}
            };

            _mockRepository.GetAllPostsAsync().Returns(Task.FromResult((IEnumerable<Post>) posts));

            // Act
            var result = await _postService.GetAllPostsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.Equal("post3", result[0].Id); // Post with highest comment count
            Assert.Equal("post1", result[1].Id);
            Assert.Equal("post2", result[2].Id);
        }

        [Fact]
        public async Task UpdatePostCommentCountAsync_ShouldReturnTrue_WhenUpdateIsSuccessful()
        {
            // Arrange
            var postId = "post1";
            var userId = "user1";
            var adjustment = 1;

            _mockRepository.UpdatePostCommentCountAsync(postId, userId, adjustment).Returns(Task.FromResult(true));

            // Act
            var result = await _postService.UpdatePostCommentCountAsync(postId, userId, adjustment);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdatePostCommentCountAsync_ShouldReturnFalse_WhenPostDoesNotExist()
        {
            // Arrange
            var postId = "post1";
            var userId = "user1";
            var adjustment = 1;

            _mockRepository.UpdatePostCommentCountAsync(postId, userId, adjustment).Returns(Task.FromResult(false));

            // Act
            var result = await _postService.UpdatePostCommentCountAsync(postId, userId, adjustment);

            // Assert
            Assert.False(result);
        }
    }
}
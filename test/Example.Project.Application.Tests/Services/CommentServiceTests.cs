using Example.Project.Application.Services;
using Example.Project.Core.Data;
using Example.Project.Core.Entities;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Example.Project.Application.Tests.Services
{
    public class CommentServiceTests
    {
        private readonly ICommentRepository _mockRepository;
        private readonly ILogger<CommentService> _mockLogger;
        private readonly CommentService _commentService;

        public CommentServiceTests()
        {
            _mockRepository = Substitute.For<ICommentRepository>();
            _mockLogger = Substitute.For<ILogger<CommentService>>();
            _commentService = new CommentService(_mockRepository, _mockLogger);
        }

        [Fact]
        public async Task AddCommentAsync_ShouldReturnCommentResponseDto_WhenCommentIsAdded()
        {
            // Arrange
            var addCommentDto = new AddCommentDto
            {
                PostId = "post1",
                UserId = "user1",
                Text = "This is a test comment"
            };

            var commentEntity = new Comment
            {
                Id = "comment1",
                PostId = addCommentDto.PostId,
                UserId = addCommentDto.UserId,
                Text = addCommentDto.Text
            };

            var commentResponseDto = new CommentResponseDto
            {
                Id = commentEntity.Id,
                Text = commentEntity.Text
            };

            _mockRepository.AddCommentAsync(Arg.Any<Comment>())
                .Returns(Task.FromResult(commentEntity));

            // Act
            var result = await _commentService.AddCommentAsync(addCommentDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(commentResponseDto.Id, result.Id);
            Assert.Equal(commentResponseDto.Text, result.Text);
            await _mockRepository.Received(1).AddCommentAsync(Arg.Any<Comment>());
        }

        [Fact]
        public async Task DeleteCommentAsync_ShouldReturnTrue_WhenCommentIsDeleted()
        {
            // Arrange
            var deleteCommentDto = new DeleteCommentDto
            {
                CommentId = "comment1",
                UserId = "user1"
            };

            var commentEntity = new Comment
            {
                Id = deleteCommentDto.CommentId,
                UserId = deleteCommentDto.UserId
            };

            _mockRepository.DeleteCommentAsync(Arg.Any<Comment>())
                .Returns(Task.FromResult(true));

            // Act
            var result = await _commentService.DeleteCommentAsync(deleteCommentDto);

            // Assert
            Assert.True(result);
            await _mockRepository.Received(1).DeleteCommentAsync(Arg.Any<Comment>());
        }

        [Fact]
        public async Task AddCommentsToPostsAsync_ShouldAddCommentsToEachPost_WhenCommentsExist()
        {
            // Arrange
            var posts = new List<PostResponseDto>
            {
                new PostResponseDto {Id = "post1"},
                new PostResponseDto {Id = "post2"}
            };

            var comment1 = new Comment
            {
                Id = "comment1",
                PostId = "post1",
                Text = "Comment 1"
            };

            var comment2 = new Comment
            {
                Id = "comment2",
                PostId = "post2",
                Text = "Comment 2"
            };

            _mockRepository.GetCommentsForPostAsync("post1", 2)
                .Returns(Task.FromResult<IEnumerable<Comment>>(new[] {comment1}));
            _mockRepository.GetCommentsForPostAsync("post2", 2)
                .Returns(Task.FromResult<IEnumerable<Comment>>(new[] {comment2}));

            // Act
            await _commentService.AddCommentsToPostsAsync(posts, 2);

            // Assert
            Assert.NotNull(posts[0].LastComments);
            Assert.Single(posts[0].LastComments);
            Assert.Equal("comment1", posts[0].LastComments.First().Id);

            Assert.NotNull(posts[1].LastComments);
            Assert.Single(posts[1].LastComments);
            Assert.Equal("comment2", posts[1].LastComments.First().Id);

            await _mockRepository.Received(1).GetCommentsForPostAsync("post1", 2);
            await _mockRepository.Received(1).GetCommentsForPostAsync("post2", 2);
        }

        [Fact]
        public async Task GetCommentsForPostAsync_ShouldReturnComments_WhenCommentsExist()
        {
            // Arrange
            var postId = "post1";
            var commentCount = 2;

            var comments = new List<Comment>
            {
                new Comment {Id = "comment1", Text = "Comment 1"},
                new Comment {Id = "comment2", Text = "Comment 2"}
            };

            _mockRepository.GetCommentsForPostAsync(postId, commentCount)
                .Returns(Task.FromResult<IEnumerable<Comment>>(comments));

            // Act
            var result = await _commentService.GetCommentsForPostAsync(postId, commentCount);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("comment1", result.First().Id);

            await _mockRepository.Received(1).GetCommentsForPostAsync(postId, commentCount);
        }
    }
}
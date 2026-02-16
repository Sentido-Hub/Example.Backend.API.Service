using System.Text;
using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;

namespace Example.Project.BenchMark.Tests
{
    [MemoryDiagnoser]
    [Config(typeof(CustomConfig))]
    public class DeleteCommentBenchmark
    {
        private DeleteComment.DeleteComment _deleteCommentFunction = null!;
        private DefaultHttpContext _httpContext = null!;
        private string _postId = "sample-post-id";
        private string _commentId = "sample-comment-id";

        [GlobalSetup]
        public void Setup()
        {
            // Substitute dependencies
            var commentService = Substitute.For<ICommentService>();
            var postService = Substitute.For<IPostService>();
            var deleteCommentValidator = Substitute.For<IValidator<DeleteCommentDto>>();
            var logger = Substitute.For<ILogger<DeleteComment.DeleteComment>>();

            // Configure substitutes
            deleteCommentValidator.Validate(Arg.Any<DeleteCommentDto>()).Returns(ValidationResult.Valid());

            commentService.DeleteCommentAsync(Arg.Any<DeleteCommentDto>())
                .Returns(Task.FromResult(true));

            postService.UpdatePostCommentCountAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>())
                .Returns(Task.FromResult(true));

            _deleteCommentFunction = new DeleteComment.DeleteComment(logger, commentService, deleteCommentValidator, postService);

            _httpContext = new DefaultHttpContext
            {
                Request =
                {
                    Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new DeleteCommentDto
                    {
                        UserId = "sample-user-id",
                        PostId = _postId,
                        CommentId = _commentId
                    }))),
                    ContentType = "application/json"
                }
            };
        }

        [Benchmark]
        public async Task<IActionResult> BenchmarkDeleteCommentFunction()
        {
            return await _deleteCommentFunction.Run(_httpContext.Request, _postId, _commentId);
        }
    }

}
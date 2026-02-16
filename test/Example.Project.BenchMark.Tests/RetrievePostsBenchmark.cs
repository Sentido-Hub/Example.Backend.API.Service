using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Responses;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Example.Project.BenchMark.Tests
{
    [MemoryDiagnoser]
    [Config(typeof(CustomConfig))]
    public class RetrievePostsBenchmark
    {
        private RetrievePosts.RetrievePosts _retrievePostsFunction = null!;
        private DefaultHttpContext _httpContext = null!;

        [GlobalSetup]
        public void Setup()
        {
            // Substitute dependencies
            var postService = Substitute.For<IPostService>();
            var commentService = Substitute.For<ICommentService>();
            var retrievePostsValidator = Substitute.For<IValidator<string>>();
            var logger = Substitute.For<ILogger<RetrievePosts.RetrievePosts>>();

            // Configure substitutes
            retrievePostsValidator.Validate(Arg.Any<string>()).Returns(ValidationResult.Valid());

            postService.GetAllPostsAsync().Returns(Task.FromResult<IList<PostResponseDto>>(new[]
            {
                new PostResponseDto { Id = "post1", UserId = "user1", Caption = "Caption 1", CommentCount = 0 },
                new PostResponseDto { Id = "post2", UserId = "user2", Caption = "Caption 2", CommentCount = 1 }
            }));

            commentService.AddCommentsToPostsAsync(Arg.Any<IList<PostResponseDto>>(), Arg.Any<int>())
                .Returns(Task.CompletedTask);

            _retrievePostsFunction = new RetrievePosts.RetrievePosts(logger, postService, commentService, retrievePostsValidator);

            _httpContext = new DefaultHttpContext
            {
                Request =
                {
                    Headers = { { "userId", "sample-user-id" } }
                }
            };
        }

        [Benchmark]
        public async Task<IActionResult> BenchmarkRetrievePostsFunction()
        {
            return await _retrievePostsFunction.Run(_httpContext.Request);
        }
    }

}
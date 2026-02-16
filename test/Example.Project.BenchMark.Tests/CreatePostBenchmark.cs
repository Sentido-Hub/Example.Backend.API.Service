using System.Text;
using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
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
    public class CreatePostBenchmark
    {
        private CreatePost.CreatePost _createPostFunction = null!;
        private DefaultHttpContext _httpContext = null!;

        [GlobalSetup]
        public void Setup()
        {
            // Substitute dependencies
            var postService = Substitute.For<IPostService>();
            var createPostValidator = Substitute.For<IValidator<CreatePostDto>>();
            var imageValidator = Substitute.For<IAsyncValidator<string>>();
            var logger = Substitute.For<ILogger<CreatePost.CreatePost>>();

            // Configure substitutes
            createPostValidator.Validate(Arg.Any<CreatePostDto>()).Returns(ValidationResult.Valid());
            imageValidator.ValidateAsync(Arg.Any<string>()).Returns(Task.FromResult(ValidationResult.Valid("https://example.com/image.jpg")));

            postService.CreatePostAsync(Arg.Any<CreatePostDto>())
                .Returns(Task.FromResult(new PostResponseDto
                {
                    Id = "new-post-id",
                    UserId = "sample-user-id",
                    Caption = "Sample Caption",
                    ImageUrl = "https://example.com/image.jpg",
                    CommentCount = 0
                }));

            _createPostFunction = new CreatePost.CreatePost(logger, postService, createPostValidator, imageValidator);

            _httpContext = new DefaultHttpContext
            {
                Request =
                {
                    Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new CreatePostDto
                    {
                        UserId = "sample-user-id",
                        Caption = "Sample Caption",
                        ImageUrl = "https://example.com/image.jpg"
                    }))),
                    ContentType = "application/json"
                }
            };
        }

        [Benchmark]
        public async Task<IActionResult> BenchmarkCreatePostFunction()
        {
            return await _createPostFunction.Run(_httpContext.Request);
        }
    }

}
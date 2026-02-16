using System.Text;
using Example.Project.AddComment;
using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.BenchMark.Tests;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;

[MemoryDiagnoser]
[Config(typeof(CustomConfig))]
public class AddCommentBenchmark
{
    private AddComment _addCommentFunction = null!;
    private DefaultHttpContext _httpContext = null!; 
    private string _postId = "sample-post-id";
    private string _userId = "sample-user-id";

    [GlobalSetup]
    public void Setup()
    {
        // Substitute dependencies
        var commentService = Substitute.For<ICommentService>();
        var postService = Substitute.For<IPostService>();
        var logger = Substitute.For<ILogger<AddComment>>();
        var validator = Substitute.For<IValidator<AddCommentDto>>();

        // Configure substitutes
        validator.Validate(Arg.Any<AddCommentDto>()).Returns(ValidationResult.Valid());

        postService.GetPostAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(Task.FromResult<PostResponseDto?>(new PostResponseDto()));

        commentService.AddCommentAsync(Arg.Any<AddCommentDto>())
            .Returns(Task.FromResult(new CommentResponseDto
            {
                Id = "new-comment-id",
                PostId = _postId,
                UserId = _userId,
                Text = "Sample Comment",
                CreatedAt = DateTime.UtcNow
            }));

        postService.UpdatePostCommentCountAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>())
            .Returns(Task.FromResult(true));
        
        _addCommentFunction = new AddComment(commentService, postService, logger, validator);
        
        _httpContext = new DefaultHttpContext
        {
            Request =
            {
                Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new AddCommentDto
                {
                    PostId = _postId,
                    UserId = _userId,
                    PostUserId = _userId,
                    Text = "This is a benchmark comment."
                }))),
                ContentType = "application/json"
            }
        };
    }

    [Benchmark]
    public async Task<IActionResult> BenchmarkAddCommentFunction()
    {
        return await _addCommentFunction.Run(_httpContext.Request, _postId);
    }
}

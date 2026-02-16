using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;

namespace Example.Project.RetrievePosts
{
    public class RetrievePosts
    {
        private readonly ILogger<RetrievePosts> _logger;
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly IValidator<string> _retrievePostsValidator;

        public RetrievePosts(ILogger<RetrievePosts> log, IPostService postService,
            ICommentService commentService, IValidator<string> retrievePostsValidator)
        {
            _logger = log;
            _postService = postService;
            _commentService = commentService;
            _retrievePostsValidator = retrievePostsValidator;
        }

        [FunctionName("RetrievePosts")]
        [OpenApiOperation(operationId: "RetrievePosts", tags: new[] {"Post"})]
        [OpenApiSecurity("function_key", SecuritySchemeType.ApiKey, Name = "code", In = OpenApiSecurityLocationType.Query)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PostResponseDto>), Description = "The list of posts.")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "posts")] HttpRequest req)
        {
            var response = new ValidationResponseDto();

            try
            {
                _logger.LogInformation("START - Retrieve Posts");

                var userId = TryGetUserId(req);

                var validationResult = _retrievePostsValidator.Validate(userId);
                if (!validationResult.IsValid)
                {
                    response.Errors.Add(validationResult.Response);
                    return new BadRequestObjectResult(response);
                }

                var posts = await _postService.GetAllPostsAsync();

                await _commentService.AddCommentsToPostsAsync(posts, 2);

                return new OkObjectResult(posts);
            }
            catch (Exception ex)
            {
                _logger.LogError("FAIL - Retrieve Posts {ExMessage}", ex.Message);

                response.Errors.Add("Retrieve Posts failed");
                return new BadRequestObjectResult(response);
            }
        }


        private string TryGetUserId(HttpRequest req)
        {
            if (req.Headers.TryGetValue("userId", out var userId))
            {
                _logger.LogInformation("UserId retrieved from header: {UserId}", userId);
                return userId;
            }

            _logger.LogWarning("UserId not found in the headers");
            return null;
        }

    }
}
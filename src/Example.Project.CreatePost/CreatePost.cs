using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;

namespace Example.Project.CreatePost
{
    public class CreatePost
    {
        private readonly ILogger<CreatePost> _logger;
        private readonly IPostService _postService;
        private readonly IValidator<CreatePostDto> _createPostValidator;
        private readonly IAsyncValidator<string> _imageValidator;

        public CreatePost(ILogger<CreatePost> log, IPostService postService, IValidator<CreatePostDto> createPostValidator, IAsyncValidator<string> imageValidator)
        {
            _logger = log;
            _postService = postService;
            _createPostValidator = createPostValidator;
            _imageValidator = imageValidator;
        }

        [FunctionName("CreatePost")]
        [OpenApiOperation(operationId: "CreatePost", tags: new[] {"Post"})]
        [OpenApiSecurity("function_key", SecuritySchemeType.ApiKey, Name = "code", In = OpenApiSecurityLocationType.Query)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(PostResponseDto), Description = "The created post.")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post", Route = "post")] HttpRequest req)
        {
            var response = new ValidationResponseDto();
            
            try
            {
                _logger.LogInformation("START - Create Post");

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var createPostDto = JsonConvert.DeserializeObject<CreatePostDto>(requestBody);

                var validationResult = _createPostValidator.Validate(createPostDto);
                if (!validationResult.IsValid)
                {
                    return new BadRequestObjectResult(validationResult.Response);
                }
                
                validationResult = await _imageValidator.ValidateAsync(createPostDto.ImageUrl);

                if (!validationResult.IsValid)
                {
                    response.Errors.Add(validationResult.Response);
                    return new BadRequestObjectResult(response);
                }

                createPostDto.ImageUrl = validationResult.Response;
                
                var createdPost = await _postService.CreatePostAsync(createPostDto);

                return new OkObjectResult(createdPost);
            }
            catch (Exception ex)
            {
                _logger.LogError("FAIL - Create Post {ExMessage}", ex.Message);
                response.Errors.Add($"Create Post failed.");
                return new BadRequestObjectResult(response);
            }
        }
    }
}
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

namespace Example.Project.AddComment
{
    public class AddComment
    {
        private readonly ILogger<AddComment> _logger;
        private readonly ICommentService _commentService;
        private readonly IPostService _postService;
        private readonly IValidator<AddCommentDto> _addCommentValidator;

        public AddComment(ICommentService commentService, IPostService postService, ILogger<AddComment> log, IValidator<AddCommentDto> addCommentValidator)
        {
            _logger = log;
            _commentService = commentService;
            _postService = postService;
            _addCommentValidator = addCommentValidator;
        }
        
        [FunctionName("AddComment")]
        [OpenApiOperation(operationId: "AddComment", tags: new[] {"Comment"})]
        [OpenApiSecurity("function_key", SecuritySchemeType.ApiKey, Name = "code", In = OpenApiSecurityLocationType.Query)]
        [OpenApiParameter(name: "postId", In = ParameterLocation.Query, Required = true, Type = typeof(string), Description = "The **Post ID** to which the comment belongs.")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(AddCommentDto), Description = "The created comment.")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "posts/{postId}/comment")]
            HttpRequest req, string postId)
        {
            var response = new ValidationResponseDto();
            
            try
            {
                _logger.LogInformation("START - Add Comment to Post {PostId}", postId);

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var addCommentDto = JsonConvert.DeserializeObject<AddCommentDto>(requestBody);
                addCommentDto.PostId = postId;

                var validationResult = _addCommentValidator.Validate(addCommentDto);
                if (!validationResult.IsValid)
                {
                    response.Errors.Add(validationResult.Response);
                    return new BadRequestObjectResult(response);
                }

                var post = await _postService.GetPostAsync(addCommentDto.PostId, addCommentDto.PostUserId);

                if (post == null)
                {
                    var errorResponse = new ValidationResponseDto();
                    errorResponse.Errors.Add($"Post ID {addCommentDto.PostId} not found for Post User ID {addCommentDto.PostUserId}");
                    
                    return new NotFoundObjectResult(errorResponse);
                }

                var createdComment = await _commentService.AddCommentAsync(addCommentDto);

                var success = await _postService.UpdatePostCommentCountAsync(addCommentDto.PostId, addCommentDto.PostUserId, 1);

                if (success) return new OkObjectResult(createdComment);
                
                _logger.LogWarning("Comment added, but post comment count was unable to be updated. " +
                                   "PostUserId: {PostUserId}" +
                                   "PostID: {PostId}", addCommentDto.PostUserId, addCommentDto.PostId);
                
                createdComment.Warnings.Add("Comment Added, but post comment count was unable to be updated");
                
                return new ObjectResult(createdComment)
                {
                    StatusCode = (int) HttpStatusCode.MultiStatus // 207 - partial success
                }; 
            }
            catch (Exception ex)
            {
                _logger.LogError("FAIL - Add Comment to Post {PostId} : {ExMessage}", postId, ex.Message);
                
                response.Errors.Add($"Add Comment failed for Post {postId}");
                return new BadRequestObjectResult(response);
            }
        }
    }
}
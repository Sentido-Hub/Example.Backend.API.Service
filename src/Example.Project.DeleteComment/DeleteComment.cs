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

namespace Example.Project.DeleteComment
{
    public class DeleteComment
    {
        private readonly ILogger<DeleteComment> _logger;
        private readonly ICommentService _commentService;
        private readonly IPostService _postService;
        private readonly IValidator<DeleteCommentDto> _deleteCommentValidator;

        public DeleteComment(ILogger<DeleteComment> log, ICommentService commentService, IValidator<DeleteCommentDto> deleteCommentValidator, IPostService postService)
        {
            _logger = log;
            _commentService = commentService;
            _postService = postService;
            _deleteCommentValidator = deleteCommentValidator;
        }

        [FunctionName("DeleteComment")]
        [OpenApiOperation(operationId: "DeleteComment", tags: new[] {"Comment"})]
        [OpenApiSecurity("function_key", SecuritySchemeType.ApiKey, Name = "code", In = OpenApiSecurityLocationType.Query)]
        [OpenApiParameter(name: "postId", In = ParameterLocation.Query, Required = true, Type = typeof(string), Description = "The **Post ID**.")]
        [OpenApiParameter(name: "commentId", In = ParameterLocation.Query, Required = true, Type = typeof(string), Description = "The **Comment ID** to delete.")]
        [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NoContent, Description = "Comment successfully deleted.")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "posts/{postId}/comments/{commentId}")]
            HttpRequest req, string postId, string commentId)
        {
            var response = new ValidationResponseDto();

            try
            {
                _logger.LogInformation("START - Delete Comment {CommentId}", commentId);

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var deleteCommentDto = JsonConvert.DeserializeObject<DeleteCommentDto>(requestBody);
                deleteCommentDto.PostId = postId;
                deleteCommentDto.CommentId = commentId;

                var validationResult = _deleteCommentValidator.Validate(deleteCommentDto);

                if (!validationResult.IsValid)
                {
                    response.Errors.Add(validationResult.Response);
                    return new BadRequestObjectResult(response);
                }

                var deleteSuccess = await _commentService.DeleteCommentAsync(deleteCommentDto);

                if (deleteSuccess)
                {
                    var updateSuccess = await _postService.UpdatePostCommentCountAsync(deleteCommentDto.PostId, deleteCommentDto.PostUserId, -1);

                    if (updateSuccess) return new OkResult();

                    _logger.LogWarning("Comment deleted, but post comment count was unable to be updated. " +
                                       "PostUserId: {PostUserId}" +
                                       "PostID: {PostId}", deleteCommentDto.PostUserId, deleteCommentDto.PostId);


                    response.Warnings.Add("Comment Deleted, but post comment count was unable to be updated");

                    return new ObjectResult(response) {StatusCode = (int) HttpStatusCode.MultiStatus}; // 207 - partial success
                }

                response.Errors.Add("comment could not be found");
                return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("FAIL - Delete Comment {CommentId} on Post {PostId} : {ExMessage}", commentId, postId, ex.Message);
                
                response.Errors.Add($"Delete Comment failed for Comment {commentId} on post {postId}");
                return new BadRequestObjectResult(response);
            }
        }
    }
}
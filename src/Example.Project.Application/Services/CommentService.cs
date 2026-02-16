using Example.Project.Application.Utils;
using Example.Project.Core.Data;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
using Microsoft.Extensions.Logging;

namespace Example.Project.Application.Services
{
    public class CommentService(ICommentRepository repository, ILogger<CommentService> logger) : ICommentService
    {
        public async Task<CommentResponseDto> AddCommentAsync(AddCommentDto commentDto)
        {
            logger.LogDebug("Adding a new comment for PostId: {PostId}", commentDto.PostId);
            var comment = await repository.AddCommentAsync(CommentMapper.ToCommentEntity(commentDto));
            return CommentMapper.ToCommentResponseDto(comment);
        }

        public async Task<bool> DeleteCommentAsync(DeleteCommentDto deleteCommentDto)
        {
            logger.LogDebug("Attempting to delete comment with Id: {CommentId} for PostId: {PostId}", deleteCommentDto.CommentId,
                deleteCommentDto.PostId);
            return await repository.DeleteCommentAsync(CommentMapper.ToCommentEntity(deleteCommentDto));
        }

        public async Task AddCommentsToPostsAsync(IList<PostResponseDto> posts, int commentCount)
        {
            logger.LogDebug("Adding comments to {PostCount} posts with a limit of {CommentCount} comments per post", 
                posts.Count, commentCount);
            var commentsDictionary = await Task.WhenAll(posts.Select(async post =>
            {
                try
                {
                    var comments = await GetCommentsForPostAsync(post.Id, commentCount);
                    return new {PostId = post.Id, Comments = comments.ToList()};
                }
                catch (Exception ex)
                {
                    logger.LogError("Error fetching comments for PostId {PostId}: {ExMessage}", post.Id, ex.Message);
                    return new {PostId = post.Id, Comments = new List<CommentResponseDto>()};
                }
            })).ContinueWith(task => task.Result.ToDictionary(x => x.PostId, x => x.Comments));

            for (int i = 0; i < posts.Count; i++)
            {
                if (commentsDictionary.TryGetValue(posts[i].Id, out var comments))
                {
                    posts[i].LastComments = comments;
                }
            }
        }


        public async Task<IEnumerable<CommentResponseDto>> GetCommentsForPostAsync(string postId, int commentCount)
        {
            var comments = await repository.GetCommentsForPostAsync(postId, commentCount);
            return comments.ToList().Select(CommentMapper.ToCommentResponseDto);
        }
    }
}
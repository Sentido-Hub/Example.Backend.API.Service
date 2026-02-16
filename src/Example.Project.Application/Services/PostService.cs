using Example.Project.Application.Utils;
using Example.Project.Core.Data;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;
using Microsoft.Extensions.Logging;

namespace Example.Project.Application.Services
{
    public class PostService(IPostRepository repository, ILogger<PostService> logger) : IPostService
    {
        public async Task<PostResponseDto> CreatePostAsync(CreatePostDto createPostDto)
        {
            logger.LogDebug("Creating a new post");
            var post = await repository.CreatePostAsync(PostMapper.ToPostEntity(createPostDto));
            return PostMapper.ToPostDto(post);
        }

        public async Task<PostResponseDto?> GetPostAsync(string postId, string userId)
        {
            logger.LogDebug("Fetching post with Id: {PostId} for UserId: {UserId}", postId, userId);
            var post = await repository.GetPostAsync(postId, userId);

            if (post == null)
            {
                logger.LogDebug("No post found for PostId: {PostId} and UserId: {UserId}", postId, userId);
            }

            return post is null ? null : PostMapper.ToPostDto(post);
        }

        public async Task<IList<PostResponseDto>> GetAllPostsAsync()
        {
            logger.LogDebug("Fetching all posts");
            var posts = await repository.GetAllPostsAsync();
            return posts.Select(PostMapper.ToPostDto)
                .OrderByDescending(a => a.CommentCount)
                .ToList();
        }

        public async Task<bool> UpdatePostCommentCountAsync(string postId, string userId, int adjustment)
        {
            logger.LogDebug("Updating comment count for PostId: {PostId}, UserId: {UserId} with adjustment: {Adjustment}", 
                postId, userId, adjustment);
            return await repository.UpdatePostCommentCountAsync(postId, userId, adjustment);
        }
    }
}
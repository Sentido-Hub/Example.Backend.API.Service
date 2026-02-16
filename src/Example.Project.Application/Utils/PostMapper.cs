using Example.Project.Core.Entities;

using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;

namespace Example.Project.Application.Utils
{
    internal static class PostMapper
    {
        internal static PostResponseDto ToPostDto(Post post)
        {
            return new PostResponseDto
            {
                Id = post.Id,
                UserId = post.UserId,
                Caption = post.Caption,
                CommentCount = post.CommentCount,
                ImageUrl = post.ImageUrl
            };
        }
        
        internal static Post ToPostEntity(CreatePostDto createPostDto)
        {
            return new Post
            {
                Id = Guid.NewGuid().ToString(),
                UserId = createPostDto.UserId,
                Caption = createPostDto.Caption,
                ImageUrl = createPostDto.ImageUrl,
                CommentCount = 0
            };
        }
    }
}
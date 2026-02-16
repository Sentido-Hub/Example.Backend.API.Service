using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;

namespace Example.Project.Application.Services
{
    public interface IPostService
    {
        Task<PostResponseDto> CreatePostAsync(CreatePostDto createPostDto);
        Task<PostResponseDto?> GetPostAsync(string postId, string userId);
        Task<IList<PostResponseDto>> GetAllPostsAsync();
        Task<bool> UpdatePostCommentCountAsync(string postId, string userId, int adjustment);
    }
}
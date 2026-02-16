using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;

namespace Example.Project.Application.Services
{
    public interface ICommentService
    {
        Task<CommentResponseDto> AddCommentAsync(AddCommentDto commentDto);
        Task<bool> DeleteCommentAsync(DeleteCommentDto deleteCommentDto);
        Task AddCommentsToPostsAsync(IList<PostResponseDto> posts, int commentCount);
        Task<IEnumerable<CommentResponseDto>> GetCommentsForPostAsync(string postId, int commentCount);
    }
}
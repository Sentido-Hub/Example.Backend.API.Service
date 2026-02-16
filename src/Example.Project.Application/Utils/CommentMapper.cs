using Example.Project.Core.Entities;
using Example.Project.Shared.DTOs.Requests;
using Example.Project.Shared.DTOs.Responses;

namespace Example.Project.Application.Utils
{
    internal static class CommentMapper
    {
        internal static CommentResponseDto ToCommentResponseDto(Comment comment)
        {
            return new CommentResponseDto
            {
                Id = comment.Id,
                Text = comment.Text,
                UserId = comment.UserId,
                PostId = comment.PostId,
                CreatedAt = comment.CreatedAt
            };
        }
        
        internal static Comment ToCommentEntity(AddCommentDto commentDto)
        {
            return new Comment
            {
                Id = Guid.NewGuid().ToString(),
                PostId = commentDto.PostId,
                Text = commentDto.Text,
                UserId = commentDto.UserId
            };
        }
        
        internal static Comment ToCommentEntity(DeleteCommentDto commentDto)
        {
            return new Comment
            {
                Id = commentDto.CommentId,
                PostId = commentDto.PostId,
                UserId = commentDto.UserId
            };
        }
    }
}
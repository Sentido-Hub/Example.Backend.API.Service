
using Example.Project.Shared.DTOs.Requests;

namespace Example.Project.Application.Validation
{
    public class DeleteCommentValidator : IValidator<DeleteCommentDto>
    {
        public ValidationResult Validate(DeleteCommentDto deleteCommentDto)
        {
            //Note: for real life scenario this would also be validated against user records
            if (!Guid.TryParse(deleteCommentDto.UserId, out var parsedUserId) || parsedUserId == Guid.Empty)
            {
                return ValidationResult.Invalid("User Id is invalid.");
            }
            
            if (!Guid.TryParse(deleteCommentDto.PostId, out var parsedPostId) || parsedPostId == Guid.Empty)
            {
                return ValidationResult.Invalid("Post Id is invalid.");
            }
            
            if (!Guid.TryParse(deleteCommentDto.CommentId, out var parsedCommentId) || parsedCommentId == Guid.Empty)
            {
                return ValidationResult.Invalid("Comment Id is invalid.");
            }
            
            return ValidationResult.Valid();
        }
    }
}
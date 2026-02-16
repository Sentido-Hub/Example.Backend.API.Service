
using Example.Project.Shared.DTOs.Requests;

namespace Example.Project.Application.Validation
{

    public class AddCommentValidator : IValidator<AddCommentDto>
    {
        public ValidationResult Validate(AddCommentDto addCommentDto)
        {
            if (string.IsNullOrWhiteSpace(addCommentDto.Text))
            {
                return ValidationResult.Invalid("Text is required.");
            }
            
            if (addCommentDto.Text.Length > 500)
            {
                return ValidationResult.Invalid("Text should be 500 characters or less.");
            }
            
            //Note: for real life scenario this would also be validated against user records
            if (!Guid.TryParse(addCommentDto.UserId, out var parsedUserId) || parsedUserId == Guid.Empty)
            {
                return ValidationResult.Invalid("User Id is invalid.");
            }

            if (!Guid.TryParse(addCommentDto.PostUserId, out var parsedPostUserId) || parsedPostUserId == Guid.Empty)
            {
                return ValidationResult.Invalid("Post User Id is invalid.");
            }
            
            if (!Guid.TryParse(addCommentDto.PostId, out var parsedPostId) || parsedPostId == Guid.Empty)
            {
                return ValidationResult.Invalid("Post Id is invalid.");
            }

            return ValidationResult.Valid();
        }

    }
}
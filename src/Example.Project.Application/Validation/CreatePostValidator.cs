
using Example.Project.Shared.DTOs.Requests;

namespace Example.Project.Application.Validation
{

    public class CreatePostValidator : IValidator<CreatePostDto>
    {
        public ValidationResult Validate(CreatePostDto createPostDto)
        {
            if (string.IsNullOrWhiteSpace(createPostDto.Caption))
            {
                return ValidationResult.Invalid("Caption is required.");
            }
            
            if (createPostDto.Caption.Length > 500)
            {
                return ValidationResult.Invalid("Caption should be 500 characters or less.");
            }
            
            //Note: for real life scenario this would also be validated against user records
            if (!Guid.TryParse(createPostDto.UserId, out var parsedUserId) || parsedUserId == Guid.Empty)
            {
                return ValidationResult.Invalid("User Id is invalid.");
            }

            return ValidationResult.Valid();
        }
    }
}
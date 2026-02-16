namespace Example.Project.Application.Validation
{
    public class RetrievePostsValidator : IValidator<string>
    {
        public ValidationResult Validate(string userId)
        {
            //Note: for real life scenario this would also be validated against user records
            if (!Guid.TryParse(userId, out var parsedUserId) || parsedUserId == Guid.Empty)
            {
                return ValidationResult.Invalid("User Id is invalid.");
            }

            return ValidationResult.Valid();
        }
    }
}
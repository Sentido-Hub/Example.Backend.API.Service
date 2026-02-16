namespace Example.Project.Application.Validation
{
    public class ValidationResult
    {
        public bool IsValid { get; }
        public string Response { get; }

        private ValidationResult(bool isValid, string response = null)
        {
            IsValid = isValid;
            Response = response;
        }

        public static ValidationResult Valid(string response) => new ValidationResult(true, response);
        public static ValidationResult Valid() => new ValidationResult(true);
        public static ValidationResult Invalid(string response) => new ValidationResult(false, response);
    }
}
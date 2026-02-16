namespace Example.Project.Application.Validation
{
    public interface IAsyncValidator<T>
    {
        Task<ValidationResult> ValidateAsync(T input);
    }
}
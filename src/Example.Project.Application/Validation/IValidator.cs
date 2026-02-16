namespace Example.Project.Application.Validation
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T input);
    }
}
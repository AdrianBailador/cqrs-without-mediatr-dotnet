namespace CqrsWithoutMediatR.Application.Abstractions;

public interface IValidator<in T>
{
    ValidationResult Validate(T instance);
}

public record ValidationResult(IReadOnlyList<ValidationFailure> Errors)
{
    public bool IsValid => Errors.Count == 0;
    public static ValidationResult Success() => new(Array.Empty<ValidationFailure>());
    public static ValidationResult Fail(params ValidationFailure[] errors) => new(errors);
}

public record ValidationFailure(string Property, string Message);

public class ValidationException : Exception
{
    public IReadOnlyList<ValidationFailure> Failures { get; }

    public ValidationException(IReadOnlyList<ValidationFailure> failures)
        : base($"{failures.Count} validation error(s).")
    {
        Failures = failures;
    }
}

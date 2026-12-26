using System.ComponentModel.DataAnnotations;
using JtDev.ValidationShowdown.Shared;

namespace JtDev.ValidationShowdown.BuiltIn;

// .NET 11: an async rule that checks the database before the endpoint runs.
public sealed class UniqueEmailAttribute : AsyncValidationAttribute
{
    public UniqueEmailAttribute()
    {
        ErrorMessage = "Email is already registered.";
    }

    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext validationContext, CancellationToken cancellationToken)
    {
        if (value is not string email || string.IsNullOrWhiteSpace(email))
            return ValidationResult.Success; // [Required] handles empty values

        var registry = validationContext.GetRequiredService<IEmailRegistry>();

        return await registry.IsTakenAsync(email, cancellationToken)
            ? new ValidationResult(FormatErrorMessage(validationContext.DisplayName), [validationContext.MemberName!])
            : ValidationResult.Success;
    }

    // Minimal APIs always call the async version; this one is never used there.
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        => throw new InvalidOperationException("Use async validation for this attribute.");
}

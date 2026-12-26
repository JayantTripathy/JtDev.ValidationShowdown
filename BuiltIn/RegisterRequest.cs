using System.ComponentModel.DataAnnotations;

namespace JtDev.ValidationShowdown.BuiltIn;

// Built-in validation: the rules live on the model, as attributes.
public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Full name must be 2 to 80 characters.")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email is not a valid email address.")]
    [UniqueEmail] // async check against the database (.NET 11)
    public string? Email { get; set; }

    [Required(ErrorMessage = "Workshop code is required.")]
    [RegularExpression(@"^[A-Z]{3}-\d{3}$", ErrorMessage = "Workshop code must look like NET-101.")]
    public string? WorkshopCode { get; set; }

    [Range(1, 5, ErrorMessage = "Seats must be between 1 and 5.")]
    public int Seats { get; set; }

    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public Address? Address { get; set; }

    [MinLength(1, ErrorMessage = "Add at least one attendee.")]
    public List<Attendee> Attendees { get; set; } = [];

    // Cross-field rules. Runs only after every property rule has passed.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Attendees.Count != Seats)
            yield return new ValidationResult(
                "Number of attendees must match the number of seats.", [nameof(Attendees)]);

        if (Seats >= 3 && string.IsNullOrWhiteSpace(CompanyName))
            yield return new ValidationResult(
                "Company name is required for group bookings (3 or more seats).", [nameof(CompanyName)]);
    }
}

public class Address
{
    [Required(ErrorMessage = "City is required.")]
    public string? City { get; set; }

    [RegularExpression(@"^\d{6}$", ErrorMessage = "PIN code must be 6 digits.")]
    public string? PinCode { get; set; }
}

public class Attendee
{
    [Required(ErrorMessage = "Attendee name is required.")]
    public string? Name { get; set; }

    [Range(16, 99, ErrorMessage = "Attendee age must be between 16 and 99.")]
    public int Age { get; set; }
}

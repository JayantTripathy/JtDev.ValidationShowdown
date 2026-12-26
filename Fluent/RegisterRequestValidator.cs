using FluentValidation;
using JtDev.ValidationShowdown.Shared;

namespace JtDev.ValidationShowdown.Fluent;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator(IEmailRegistry emails)
    {
        RuleFor(x => x.FullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(2, 80).WithMessage("Full name must be 2 to 80 characters.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid email address.")
            .MustAsync(async (email, ct) => !await emails.IsTakenAsync(email!, ct))
            .WithMessage("Email is already registered.");

        RuleFor(x => x.WorkshopCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Workshop code is required.")
            .Matches(@"^[A-Z]{3}-\d{3}$").WithMessage("Workshop code must look like NET-101.");

        RuleFor(x => x.Seats)
            .InclusiveBetween(1, 5).WithMessage("Seats must be between 1 and 5.");

        // Conditional rule: only for group bookings.
        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Company name is required for group bookings (3 or more seats).")
            .When(x => x.Seats >= 3);

        // Nested object.
        RuleFor(x => x.Address)
            .NotNull().WithMessage("Address is required.");
        RuleFor(x => x.Address!)
            .SetValidator(new AddressValidator())
            .When(x => x.Address is not null);

        // Collection, plus a cross-field rule (attendees must match seats).
        RuleFor(x => x.Attendees)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Add at least one attendee.")
            .Must((request, attendees) => attendees.Count == request.Seats)
            .WithMessage("Number of attendees must match the number of seats.");
        RuleForEach(x => x.Attendees)
            .SetValidator(new AttendeeValidator());
    }
}

public class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.");

        RuleFor(x => x.PinCode)
            .Matches(@"^\d{6}$").WithMessage("PIN code must be 6 digits.")
            .When(x => !string.IsNullOrEmpty(x.PinCode));
    }
}

public class AttendeeValidator : AbstractValidator<Attendee>
{
    public AttendeeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Attendee name is required.");

        RuleFor(x => x.Age)
            .InclusiveBetween(16, 99).WithMessage("Attendee age must be between 16 and 99.");
    }
}

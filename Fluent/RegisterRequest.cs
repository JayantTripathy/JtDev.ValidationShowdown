namespace JtDev.ValidationShowdown.Fluent;

// FluentValidation: the model is plain, the rules live in a separate validator class.
public class RegisterRequest
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? WorkshopCode { get; set; }
    public int Seats { get; set; }
    public string? CompanyName { get; set; }
    public Address? Address { get; set; }
    public List<Attendee> Attendees { get; set; } = [];
}

public class Address
{
    public string? City { get; set; }
    public string? PinCode { get; set; }
}

public class Attendee
{
    public string? Name { get; set; }
    public int Age { get; set; }
}

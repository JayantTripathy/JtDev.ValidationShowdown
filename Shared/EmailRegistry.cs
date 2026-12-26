namespace JtDev.ValidationShowdown.Shared;

// Pretend database: which emails are already registered for the workshop.
public interface IEmailRegistry
{
    Task<bool> IsTakenAsync(string email, CancellationToken cancellationToken = default);
}

public sealed class InMemoryEmailRegistry : IEmailRegistry
{
    private static readonly HashSet<string> Taken =
        new(StringComparer.OrdinalIgnoreCase) { "taken@example.com" };

    public async Task<bool> IsTakenAsync(string email, CancellationToken cancellationToken = default)
    {
        await Task.Delay(20, cancellationToken); // simulate a database call
        return Taken.Contains(email);
    }
}

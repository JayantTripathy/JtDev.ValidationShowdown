# JtDev.ValidationShowdown

Sample code for the article **Built-in Validation vs FluentValidation in .NET 11 Minimal APIs: Which Should You Use?** on [jayanttripathy.com](https://jayanttripathy.com/dotnet-11-minimal-api-validation-vs-fluentvalidation/).

The same workshop registration API is built twice, with the same rules and the same error messages:

| Endpoint | Validation |
|---|---|
| `POST /builtin/registrations` | Built-in Minimal API validation (`AddValidation()`, DataAnnotations, `IValidatableObject`, async `UniqueEmailAttribute`) |
| `POST /fluent/registrations` | FluentValidation 12 (`RegisterRequestValidator`, run by `ValidationFilter<T>`) |

Rules covered: required fields, length, regex format, range, a conditional rule (company name for 3+ seats), a nested object (address), a collection (attendees), a cross-field rule (attendees must match seats) and an async database check (email already registered).

## Run it

Requires the **.NET 11 SDK** (the async validation attribute is new in .NET 11).

```bash
dotnet run
```

The API listens on `http://localhost:5080`. Open `JtDev.ValidationShowdown.http` in Visual Studio, VS Code (REST Client) or Rider and send the requests. `taken@example.com` is treated as already registered.

## Project layout

- `BuiltIn/` – request model with attributes, and `UniqueEmailAttribute`
- `Fluent/` – plain request model, validators and the endpoint filter
- `Shared/` – the in-memory email registry used by both

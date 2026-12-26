using FluentValidation;
using JtDev.ValidationShowdown.Shared;
using BuiltIn = JtDev.ValidationShowdown.BuiltIn;
using Fluent = JtDev.ValidationShowdown.Fluent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IEmailRegistry, InMemoryEmailRegistry>();

// Option 1: built-in validation (.NET 10+), one line.
builder.Services.AddValidation();

// Option 2: FluentValidation, register every validator in this project.
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

// Built-in: validated automatically before the handler runs.
app.MapPost("/builtin/registrations", (BuiltIn.RegisterRequest request) =>
    TypedResults.Created($"/registrations/{Guid.NewGuid()}",
        new { request.FullName, request.WorkshopCode, request.Seats }));

// FluentValidation: validated by our endpoint filter.
app.MapPost("/fluent/registrations", (Fluent.RegisterRequest request) =>
    TypedResults.Created($"/registrations/{Guid.NewGuid()}",
        new { request.FullName, request.WorkshopCode, request.Seats }))
    .AddEndpointFilter<Fluent.ValidationFilter<Fluent.RegisterRequest>>()
    .DisableValidation(); // FluentValidation owns this endpoint

app.Run();

# FastEndpoints Project - AI Coding Agent Instructions

## Architecture Overview

This is a **FastEndpoints-based ASP.NET Core API** (.NET 10) following vertical slice architecture:
- **Features** organized by domain entity (`Features/Monkeys/`) containing all related endpoints
- **Common** contains shared infrastructure: Domain models, Commands, Events, Middleware, Preprocessors, Persistence
- **Endpoint Groups** define route prefixes and shared configuration (`MonkeyGroup` → `/api/monkeys`)

## Key Patterns & Conventions

### Endpoint Structure
All endpoints follow this pattern (see `CreateMonkeyEndpoint.cs`):
```csharp
public class XEndpoint(Dependencies deps) : Endpoint<TRequest, TResponse>
{
    public override void Configure() {
        Post/Get/Delete("");
        Group<MonkeyGroup>();  // Inherits /api/monkeys prefix
        // Optional: DontThrowIfValidationFails(), AllowAnonymous()
    }
    
    public override async Task HandleAsync(TRequest req, CancellationToken ct) {
        // Business logic here
        // Use repository directly (injected via primary constructor)
        // Publish events: await new SomeEvent().PublishAsync(Mode.WaitForAll, ct);
        // Execute commands: await new SomeCommand().ExecuteAsync(ct);
    }
}
```

### Domain Models
- Rich domain models with **private setters** and **static factory methods** (`Monkey.Create()`)
- Private parameterless constructors prevent direct instantiation
- See `Common/Domain/Monkeys/Monkey.cs` for pattern

### Request/Response Objects
- Use **records** for requests/responses (`record CreateMonkeyRequest(...)`)
- Nested DTOs inside response records for organization (`GetMonkeysResponse.MonkeyDto`)
- Route parameters auto-bind by name (`record DeleteMonkeyRequest(Guid Id)` binds from `/{Id}`)

### Validation
- FluentValidation validators inherit `Validator<TRequest>` and are auto-discovered
- Use `DontThrowIfValidationFails()` + `AddError()` + `Send.ErrorsAsync()` for custom validation

### Commands & Events
- **Commands** (`ICommand`) for business operations with side effects (emails, external calls)
- **Events** (`IEvent`) for loosely-coupled notifications (logging, analytics)
- Both use FastEndpoints' built-in mediator pattern
- Command middleware logged via `CommandLogger<,>` registered in `Program.cs`

### Preprocessors
- Global request logging via `LoggingPreProcessor<TRequest>` configured in `Program.cs`
- Applied to all endpoints with `Order.Before`

### Persistence
- In-memory repository pattern (`MonkeyRepository`) - singleton registered in DI
- Replace with EF Core/Dapper as needed, keep abstraction

## Project Setup & Configuration

### Running the Application
```bash
dotnet run --project FastWebApi/FastWebApi.csproj
# Or use IDE launch profiles from Properties/launchSettings.json
```

### Dependencies
- **FastEndpoints** v7.0.1 - Core framework
- **FastEndpoints.Swagger** v7.0.1 - API documentation
- Target: .NET 10.0 with nullable reference types enabled

### Global Usings
All files have implicit access to `FastEndpoints` namespace via `GlobalUsings.cs`

## File Organization Rules

- **New endpoints**: Create in `Features/{EntityName}/` folder
- **Shared domain**: Add to `Common/Domain/{EntityName}/`
- **Events/Commands**: Separate files in `Common/Events/` or `Common/Commands/`
- **Handlers**: Co-located with their event/command in same file
- **Groups**: One per feature/entity to define route structure

## Common Gotchas

1. **Endpoint naming**: Class name doesn't affect routing - use `Configure()` method
2. **Route binding**: Property names in request records must match route parameter names exactly
3. **No response type**: Endpoints without `TResponse` default to 204 No Content
4. **Validation**: Validators must be public classes in same namespace or explicitly registered
5. **Event publish modes**: `Mode.WaitForAll` vs `Mode.WaitForNone` vs `Mode.WaitForAny`

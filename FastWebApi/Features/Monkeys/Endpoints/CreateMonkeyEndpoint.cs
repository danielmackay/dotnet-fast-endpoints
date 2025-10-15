using FastWebApi.Common.Persistence;
using FastWebApi.Features.Monkeys.Commands;
using FastWebApi.Features.Monkeys.Events;
using FluentValidation;

namespace FastWebApi.Features.Monkeys.Endpoints;

public record CreateMonkeyRequest(string Name, int Age, string Temperament);

public class AddMonkeyEndpoint(MonkeyRepository repository) : Endpoint<CreateMonkeyRequest>
{
    public override void Configure()
    {
        Post("");
        Group<MonkeyGroup>();
        DontThrowIfValidationFails();
    }

    public override async Task HandleAsync(CreateMonkeyRequest req, CancellationToken ct)
    {
        // NOTE: This could be custom logic (as below) or a result from your domain layer
        var monkeyCount = repository.GetAll().Count;
        if (monkeyCount >= 5)
        {
            AddError("Monkey limit reached. Cannot add more monkeys.");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        var temperament = Enum.Parse<Common.Domain.Monkeys.Temperament>(req.Temperament, true);
        var monkey = Common.Domain.Monkeys.Monkey.Create(req.Name, req.Age, temperament);
        repository.Create(monkey);

        // publish event to loosely couple changes
        await new MonkeyCreatedEvent(req.Name, req.Age).PublishAsync(Mode.WaitForAll, ct);

        // Added command to separate logic
        await new EmailZooCommand(req.Name, req.Age).ExecuteAsync(ct);

        // This will default to returning a 204 as our endpoint does not have a response type
    }
}

public class CreateMonkeyValidator : Validator<CreateMonkeyRequest>
{
    public CreateMonkeyValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Age).GreaterThan(0);
        RuleFor(x => x.Temperament)
            .Must(temperament => Enum.TryParse<Common.Domain.Monkeys.Temperament>(temperament, true, out _))
            .WithMessage("Temperament must be a valid value.");
    }
}

public class CreateMonkeySummary : Summary<AddMonkeyEndpoint>
{
    public CreateMonkeySummary()
    {
        Summary = "Create a new monkey";
        Description = "Adds a new monkey to the collection. The system has a maximum limit of 5 monkeys.";
        
        Response(204, "Monkey created successfully");
        Response(400, "Invalid request data or monkey limit reached");
        Response(500, "Internal server error");
        
        ExampleRequest = new CreateMonkeyRequest(
            Name: "Bubbles",
            Age: 4,
            Temperament: "Playful"
        );
    }
}

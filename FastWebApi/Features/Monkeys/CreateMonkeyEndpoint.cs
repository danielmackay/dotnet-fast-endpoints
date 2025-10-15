using FastWebApi.Common.Persistence;
using FluentValidation;

namespace FastWebApi.Features.Monkeys;

public record CreateMonkeyRequest(string Name, int Age, string Temperament);

public class AddMonkeyEndpoint(MonkeyRepository repository) : Endpoint<CreateMonkeyRequest>
{
    public override void Configure()
    {
        Post("/api/monkeys");
        AllowAnonymous();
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

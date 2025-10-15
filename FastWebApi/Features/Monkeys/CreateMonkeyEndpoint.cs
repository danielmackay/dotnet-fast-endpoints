using FluentValidation;

namespace FastWebApi.Features.Monkeys;

public record CreateMonkeyRequest(string Name, int Age, string Temperament);

public class AddMonkeyEndpoint : Endpoint<CreateMonkeyRequest>
{
    public override void Configure()
    {
        Post("/api/monkeys");
        AllowAnonymous();
    }

    public override Task HandleAsync(CreateMonkeyRequest req, CancellationToken ct)
    {
        var temperament = Enum.Parse<Common.Domain.Monkeys.Temperament>(req.Temperament, true);
        var monkey = Common.Domain.Monkeys.Monkey.Create(req.Name, req.Age, temperament);
        var repository = Resolve<Common.Persistence.MonkeyRepository>();
        repository.Create(monkey);

        return Task.CompletedTask;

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

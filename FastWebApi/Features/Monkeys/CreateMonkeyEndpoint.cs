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

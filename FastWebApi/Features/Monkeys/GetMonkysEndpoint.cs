using FastEndpoints;
using FastWebApi.Common.Persistence;

namespace FastWebApi.Features.Monkeys;

public record GetMonkeysResponse(List<GetMonkeysResponse.MonkeyDto> Monkeys)
{
    public record MonkeyDto(Guid Id, string Name, int Age, string Temperament);
}

public class GetMonkeysEndpoint(MonkeyRepository repository) : EndpointWithoutRequest<GetMonkeysResponse>
{
    public override void Configure()
    {
        Get("/api/monkeys");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var monkeys = repository.GetAll()
            .Select(m => new GetMonkeysResponse.MonkeyDto(m.Id, m.Name, m.Age, m.Temperament.ToString()))
            .ToList();

        await Send.OkAsync(new GetMonkeysResponse(monkeys), cancellation: ct);
    }
}

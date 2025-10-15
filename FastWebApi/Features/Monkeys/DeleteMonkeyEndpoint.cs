using FastWebApi.Common.Persistence;

namespace FastWebApi.Features.Monkeys;

// NOTE: Id gets bound from the route to the request.
// See: https://fast-endpoints.com/docs/model-binding
public record DeleteMonkeyRequest(Guid Id);

public class DeleteMonkeyEndpoint(MonkeyRepository repository) : Endpoint<DeleteMonkeyRequest>
{
    public override void Configure()
    {
        Delete("/api/monkeys/{Id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeleteMonkeyRequest req, CancellationToken ct)
    {
        var deleted = repository.Delete(req.Id);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}

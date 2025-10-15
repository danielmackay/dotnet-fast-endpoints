using FastEndpoints.Swagger;

namespace FastWebApi.Features.Monkeys.Endpoints;

public class MonkeyGroup : Group
{
    public MonkeyGroup()
    {
        base.Configure("/api/monkeys", e =>
        {
            e.Description(x => x
                .ProducesProblemDetails(500)
                .AutoTagOverride("Monkeys")
                .WithGroupName("Monkeys")
            );
            e.AllowAnonymous();
        });
    }
}

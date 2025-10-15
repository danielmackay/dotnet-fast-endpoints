using FastWebApi.Common.Persistence;

namespace FastWebApi.Features.Monkeys.Events;

public record MonkeyCreatedEvent(string MonkeyName, int MonkeyAge) : IEvent;

public class MonkeyCreatedEventHandler : IEventHandler<MonkeyCreatedEvent>
{
    private readonly ILogger<MonkeyCreatedEventHandler> _logger;
    private readonly MonkeyRepository _repository;

    public MonkeyCreatedEventHandler(ILogger<MonkeyCreatedEventHandler> logger, MonkeyRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public Task HandleAsync(MonkeyCreatedEvent eventModel, CancellationToken ct)
    {
        var remainingCapacity = 5 - _repository.GetAll().Count;

        _logger.LogInformation(
            "Monkey '{MonkeyName}' (age {MonkeyAge}) has been created. Zoo capacity has decreased to {RemainingCapacity} available spots.",
            eventModel.MonkeyName,
            eventModel.MonkeyAge,
            remainingCapacity);

        return Task.CompletedTask;
    }
}

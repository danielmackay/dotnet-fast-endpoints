namespace FastWebApi.Features.Monkeys.Commands;

public record EmailZooCommand(string MonkeyName, int MonkeyAge) : ICommand;

public class EmailZooCommandHandler : ICommandHandler<EmailZooCommand>
{
    private readonly ILogger<EmailZooCommandHandler> _logger;

    public EmailZooCommandHandler(ILogger<EmailZooCommandHandler> logger)
    {
        _logger = logger;
    }

    public Task ExecuteAsync(EmailZooCommand zooCommand, CancellationToken ct)
    {
        var to = "admin@example.com";
        var subject = "New Monkey Added";
        var body = $"A new monkey named {zooCommand.MonkeyName} (age {zooCommand.MonkeyAge}) has been added to the collection.";

        _logger.LogInformation(
            "Email sent to zoo - To: {To}, Subject: {Subject}, Body: {Body}",
            to,
            subject,
            body);

        return Task.CompletedTask;
    }
}

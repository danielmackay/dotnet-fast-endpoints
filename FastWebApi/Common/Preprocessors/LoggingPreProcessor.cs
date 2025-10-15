using System.Text.Json;

namespace FastWebApi.Common.Preprocessors;

public class LoggingPreProcessor<TRequest> : IGlobalPreProcessor
{
    private readonly ILogger<LoggingPreProcessor<TRequest>> _logger;

    public LoggingPreProcessor(ILogger<LoggingPreProcessor<TRequest>> logger)
    {
        _logger = logger;
    }

    public Task PreProcessAsync(IPreProcessorContext context, CancellationToken ct)
    {
        var endpointName = context.HttpContext.GetEndpoint()?.DisplayName ?? "Unknown";
        var request = context.Request;
        
        var requestJson = request is not null 
            ? JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = false })
            : "No request body";

        _logger.LogInformation(
            "Calling endpoint: {Endpoint} with request: {Request}",
            endpointName,
            requestJson);

        return Task.CompletedTask;
    }
}

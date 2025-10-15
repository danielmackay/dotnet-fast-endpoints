using FastEndpoints.Swagger;
using FastWebApi.Common.Persistence;
using FastWebApi.Common.Preprocessors;
using FastWebApi.Common.Middleware;

var bld = WebApplication.CreateBuilder();
bld.Services
    .AddSingleton<MonkeyRepository>()
    .AddFastEndpoints()
    .SwaggerDocument()
    .AddCommandMiddleware(c => c.Register(typeof(CommandLogger<,>)));

var app = bld.Build();
app.UseFastEndpoints(c =>
    {
        c.Endpoints.Configurator = ep =>
        {
            ep.PreProcessor<LoggingPreProcessor<object>>(Order.Before);
        };
    })
    .UseSwaggerGen();

app.Run();

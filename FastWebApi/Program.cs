using FastEndpoints.Swagger;
using FastWebApi.Common.Persistence;
using FastWebApi.Common.Preprocessors;

var bld = WebApplication.CreateBuilder();
bld.Services
    .AddSingleton<MonkeyRepository>()
    .AddFastEndpoints()
    .SwaggerDocument();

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

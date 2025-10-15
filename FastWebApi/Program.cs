using FastEndpoints;
using FastEndpoints.Swagger;
using FastWebApi.Common.Persistence;

var bld = WebApplication.CreateBuilder();
bld.Services
    .AddSingleton<MonkeyRepository>()
    .AddFastEndpoints()
    .SwaggerDocument();

var app = bld.Build();
app.UseFastEndpoints()
    .UseSwaggerGen();

app.Run();

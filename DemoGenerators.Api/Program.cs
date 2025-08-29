using System.Text.Json.Serialization;
using DemoGenerators.Api;
using DemoGenerators.Domain;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

builder.Services
    .AddTransient<IDbSession, DbSession>()
    // .AddServicesManually();
    .AddGeneratedDecorators();

var app = builder.Build();

var todosApi = app.MapGroup("/todos");

todosApi.MapGet("/", (IDbSession session) => session.GetAll());

todosApi.MapGet("/{id}", (int id, IDbSession session) =>
    session.GetById(id) is { } todo
        ? Results.Ok(todo)
        : Results.NotFound());

app.Run();

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
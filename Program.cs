using CqrsWithoutMediatR.Api;
using CqrsWithoutMediatR.Domain;
using CqrsWithoutMediatR.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IEventBus, LoggingEventBus>();

// CQRS — handlers, dispatchers, validators (auto-registered via Scrutor)
builder.Services.AddCqrs();

// Behaviors — outermost decorator first applied last (LIFO order)
builder.Services.AddCqrsBehaviors();

var app = builder.Build();

app.MapOrderEndpoints();

app.Run();

public partial class Program;

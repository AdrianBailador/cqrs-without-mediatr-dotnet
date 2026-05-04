# CQRS Without MediatR

Companion repo for the article *[CQRS Without MediatR: Hand-Rolled Command and Query Handlers in .NET](https://adrianbailador.github.io/blog/57-cqrs-without-mediatr-dotnet/)*.

A working .NET 8 demo of CQRS implemented from scratch using only the built-in DI container plus [Scrutor](https://github.com/khellang/Scrutor) for assembly scanning and decorator wiring. No MediatR, no third-party mediator library.

## What's inside

- **`ICommand` / `IQuery`** — five marker and handler interfaces in `src/Application/Abstractions/ICommand.cs`
- **Dispatchers** — `CommandDispatcher` and `QueryDispatcher` resolving handlers from `IServiceProvider` (`src/Application/Abstractions/Dispatchers.cs`)
- **Pipeline behaviors** — `LoggingCommandHandler` and `ValidationCommandHandler` decorators (`src/Application/Behaviors/`)
- **Auto-registration** — `services.AddCqrs()` scans the assembly and registers every handler and validator in one call (`src/Api/CqrsRegistration.cs`)
- **Two endpoint styles** — `POST /orders` injects the handler directly; `GET /orders/{id}` goes through the dispatcher

## Run it

```bash
dotnet run
```

Then create an order:

```bash
curl -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerEmail": "alice@example.com",
    "lines": [{ "sku": "SKU-1", "quantity": 2, "unitPrice": 9.99 }]
  }'
```

Read it back with the `id` returned:

```bash
curl http://localhost:5080/orders/<id>
```

A request file is included at `CqrsWithoutMediatR.http` if your IDE supports it.

## Run the tests

```bash
dotnet test
```

Two suites: `CreateOrderHandlerTests` (handler with NSubstitute mocks) and `CreateOrderValidatorTests` (validator unit tests).

## Project layout

```
.
├── CqrsWithoutMediatR.csproj         # ASP.NET Core host
├── Program.cs                         # DI wiring + endpoint mapping
├── src/
│   ├── Domain/                        # Order, OrderId, OrderLine, events, ports
│   ├── Application/
│   │   ├── Abstractions/              # ICommand, IQuery, dispatchers, validators
│   │   ├── Behaviors/                 # Logging + Validation decorators
│   │   └── Orders/                    # CreateOrder, GetOrderById, validators
│   ├── Infrastructure/                # InMemoryOrderRepository, LoggingEventBus
│   └── Api/                           # Endpoints + CQRS registration extensions
└── tests/
    └── CqrsWithoutMediatR.Tests/      # xUnit + NSubstitute
```

## Why no MediatR

The article covers the long version. Short version: CQRS is a pattern, the package is just one implementation of it, and the .NET DI container is enough on its own. This repo is the proof.

## License

MIT

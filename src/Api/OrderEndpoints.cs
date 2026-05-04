using CqrsWithoutMediatR.Application.Abstractions;
using CqrsWithoutMediatR.Application.Orders;
using CqrsWithoutMediatR.Domain;

namespace CqrsWithoutMediatR.Api;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        // Direct handler injection — no dispatcher needed for typed endpoints.
        app.MapPost("/orders", async (
            CreateOrderRequest request,
            ICommandHandler<CreateOrder, OrderId> handler,
            CancellationToken ct) =>
        {
            try
            {
                var command = new CreateOrder(
                    request.CustomerEmail,
                    request.Lines.Select(l => new OrderLine(l.Sku, l.Quantity, l.UnitPrice)).ToList());

                var orderId = await handler.HandleAsync(command, ct);
                return Results.Created($"/orders/{orderId.Value}", new { orderId = orderId.Value });
            }
            catch (ValidationException ex)
            {
                return Results.ValidationProblem(
                    ex.Failures.GroupBy(f => f.Property)
                              .ToDictionary(g => g.Key, g => g.Select(f => f.Message).ToArray()));
            }
        });

        // Dispatcher version — kept here so the demo shows both styles.
        app.MapGet("/orders/{id:guid}", async (
            Guid id,
            IQueryDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var dto = await dispatcher.SendAsync(new GetOrderById(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        return app;
    }
}

public record CreateOrderRequest(string CustomerEmail, IReadOnlyList<OrderLineRequest> Lines);
public record OrderLineRequest(string Sku, int Quantity, decimal UnitPrice);

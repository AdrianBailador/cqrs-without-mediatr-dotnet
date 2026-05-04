using CqrsWithoutMediatR.Application.Abstractions;
using CqrsWithoutMediatR.Domain;

namespace CqrsWithoutMediatR.Application.Orders;

public record GetOrderById(Guid OrderId) : IQuery<OrderDto?>;

public record OrderDto(Guid Id, string CustomerEmail, decimal Total, DateTimeOffset CreatedAt, IReadOnlyList<OrderLine> Lines);

public class GetOrderByIdHandler : IQueryHandler<GetOrderById, OrderDto?>
{
    private readonly IOrderRepository _orders;

    public GetOrderByIdHandler(IOrderRepository orders) => _orders = orders;

    public async Task<OrderDto?> HandleAsync(GetOrderById query, CancellationToken ct = default)
    {
        var order = await _orders.GetByIdAsync(new OrderId(query.OrderId), ct);
        if (order is null) return null;

        return new OrderDto(order.Id.Value, order.CustomerEmail, order.Total, order.CreatedAt, order.Lines);
    }
}

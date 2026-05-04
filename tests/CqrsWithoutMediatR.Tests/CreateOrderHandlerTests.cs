using CqrsWithoutMediatR.Application.Orders;
using CqrsWithoutMediatR.Domain;
using NSubstitute;

namespace CqrsWithoutMediatR.Tests;

public class CreateOrderHandlerTests
{
    [Fact]
    public async Task Persists_order_and_publishes_event()
    {
        var orders = Substitute.For<IOrderRepository>();
        var events = Substitute.For<IEventBus>();
        var sut = new CreateOrderHandler(orders, events);

        var command = new CreateOrder(
            "alice@example.com",
            new List<OrderLine> { new("SKU-1", 2, 9.99m) });

        var orderId = await sut.HandleAsync(command);

        Assert.NotEqual(default, orderId);
        await orders.Received(1).SaveAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        await events.Received(1).PublishAsync(
            Arg.Is<OrderCreated>(e => e.CustomerEmail == "alice@example.com" && e.Total == 19.98m),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Throws_when_no_lines()
    {
        var sut = new CreateOrderHandler(Substitute.For<IOrderRepository>(), Substitute.For<IEventBus>());
        var command = new CreateOrder("alice@example.com", new List<OrderLine>());

        await Assert.ThrowsAsync<ArgumentException>(() => sut.HandleAsync(command));
    }
}

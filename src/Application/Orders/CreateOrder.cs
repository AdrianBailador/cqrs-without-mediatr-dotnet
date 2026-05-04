using CqrsWithoutMediatR.Application.Abstractions;
using CqrsWithoutMediatR.Domain;

namespace CqrsWithoutMediatR.Application.Orders;

public record CreateOrder(string CustomerEmail, IReadOnlyList<OrderLine> Lines) : ICommand<OrderId>;

public class CreateOrderHandler : ICommandHandler<CreateOrder, OrderId>
{
    private readonly IOrderRepository _orders;
    private readonly IEventBus _events;

    public CreateOrderHandler(IOrderRepository orders, IEventBus events)
    {
        _orders = orders;
        _events = events;
    }

    public async Task<OrderId> HandleAsync(CreateOrder command, CancellationToken ct = default)
    {
        var order = Order.Create(command.CustomerEmail, command.Lines);

        await _orders.SaveAsync(order, ct);
        await _events.PublishAsync(new OrderCreated(order.Id, order.CustomerEmail, order.Total), ct);

        return order.Id;
    }
}

public class CreateOrderValidator : IValidator<CreateOrder>
{
    public ValidationResult Validate(CreateOrder instance)
    {
        var errors = new List<ValidationFailure>();

        if (string.IsNullOrWhiteSpace(instance.CustomerEmail) || !instance.CustomerEmail.Contains('@'))
            errors.Add(new ValidationFailure(nameof(CreateOrder.CustomerEmail), "A valid email is required."));

        if (instance.Lines is null || instance.Lines.Count == 0)
            errors.Add(new ValidationFailure(nameof(CreateOrder.Lines), "At least one order line is required."));
        else
        {
            for (var i = 0; i < instance.Lines.Count; i++)
            {
                var line = instance.Lines[i];
                if (line.Quantity <= 0)
                    errors.Add(new ValidationFailure($"Lines[{i}].Quantity", "Quantity must be greater than zero."));
                if (line.UnitPrice < 0)
                    errors.Add(new ValidationFailure($"Lines[{i}].UnitPrice", "Unit price cannot be negative."));
            }
        }

        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(errors.ToArray());
    }
}

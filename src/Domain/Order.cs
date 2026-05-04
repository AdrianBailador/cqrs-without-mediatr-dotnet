namespace CqrsWithoutMediatR.Domain;

public class Order
{
    public OrderId Id { get; private set; }
    public string CustomerEmail { get; private set; }
    public IReadOnlyList<OrderLine> Lines { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Order(OrderId id, string customerEmail, IReadOnlyList<OrderLine> lines, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerEmail = customerEmail;
        Lines = lines;
        Total = lines.Sum(l => l.LineTotal);
        CreatedAt = createdAt;
    }

    public static Order Create(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("Customer email is required.", nameof(customerEmail));
        if (lines.Count == 0)
            throw new ArgumentException("Order must have at least one line.", nameof(lines));

        return new Order(OrderId.New(), customerEmail, lines, DateTimeOffset.UtcNow);
    }
}

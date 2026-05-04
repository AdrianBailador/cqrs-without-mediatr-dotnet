namespace CqrsWithoutMediatR.Domain;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}

public record OrderCreated(OrderId OrderId, string CustomerEmail, decimal Total) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}

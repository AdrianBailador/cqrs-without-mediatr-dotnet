using CqrsWithoutMediatR.Domain;
using Microsoft.Extensions.Logging;

namespace CqrsWithoutMediatR.Infrastructure;

public class LoggingEventBus : IEventBus
{
    private readonly ILogger<LoggingEventBus> _logger;

    public LoggingEventBus(ILogger<LoggingEventBus> logger) => _logger = logger;

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct = default) where TEvent : IDomainEvent
    {
        _logger.LogInformation("Domain event published: {Event} {@Payload}", typeof(TEvent).Name, @event);
        return Task.CompletedTask;
    }
}

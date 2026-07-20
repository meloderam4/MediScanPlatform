namespace MediScan.Domain.Common;

/// <summary>
/// Domain event base for event-driven architecture and future microservice extraction.
/// </summary>
public abstract class DomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

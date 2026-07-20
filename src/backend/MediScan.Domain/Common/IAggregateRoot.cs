namespace MediScan.Domain.Common;

/// <summary>
/// Aggregate root marker interface for DDD bounded contexts.
/// </summary>
public interface IAggregateRoot
{
    Guid Id { get; }
}

using Kawa.Domain.Enums;

namespace Kawa.Domain.Events;

public sealed record ClientRegisteredEvent(
    Guid ClientId,
    ClientType ClientType) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

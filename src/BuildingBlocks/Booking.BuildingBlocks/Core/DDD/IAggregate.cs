namespace Booking.BuildingBlocks.Core.DDD
{
    public interface IAggregate<TId> : IEntity<TId>
    {
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
        void ClearDomainEvents();
        void AddDomainEvent(IDomainEvent domainEvent);
        void RemoveDomainEvent(IDomainEvent domainEvent);

    }

    
}

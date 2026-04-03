using MediatR;

namespace Booking.BuildingBlocks.Core.DDD
{
    public  interface IDomainEvent : INotification
    {
        Guid EventId => new Guid();
        DateTime OccurredOn { get; init; }
        public string? EventType => GetType().AssemblyQualifiedName;

    }
}

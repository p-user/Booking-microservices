namespace Booking.BuildingBlocks.Core.DDD
{
    public abstract class Entity : IEntity
    {
        public DateTime CreatedAt { get ; init ; }
        public DateTime LastUpdatedAt { get ; init ; }
        public string CreatedBy { get ; init; }
        public string LastUpdatedBy { get; set; }
    }

    public abstract class Entity<TId> : Entity, IEntity<TId>
    {
        public TId Id { get; init; }
    }
}

namespace Booking.BuildingBlocks.Core.DDD
{
    public abstract class Entity : IEntity
    {
        public DateTime CreatedAt { get ; set ; }
        public DateTime LastUpdatedAt { get ; set ; }
        public string CreatedBy { get ; set ; }
        public string LastUpdatedBy { get; set; }
    }

    public abstract class Entity<TId> : Entity, IEntity<TId>
    {
        public TId Id { get; init; }
    }
}

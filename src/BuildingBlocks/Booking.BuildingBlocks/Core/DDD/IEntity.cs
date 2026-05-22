namespace Booking.BuildingBlocks.Core.DDD
{
    public interface IEntity
    {
        DateTime CreatedAt { get; set; }
        DateTime LastUpdatedAt { get; set; }
        string CreatedBy { get; set; }
        string LastUpdatedBy { get; set; }
    }

    public interface IEntity<TId> : IEntity
    {
        TId Id { get; init; }
    }
}


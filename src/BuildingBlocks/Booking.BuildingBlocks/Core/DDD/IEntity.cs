namespace Booking.BuildingBlocks.Core.DDD
{
    public interface IEntity
    {
        DateTime CreatedAt { get; init; }
        DateTime LastUpdatedAt { get; init; }
        string CreatedBy { get; init; }
        string LastUpdatedBy { get; set; }
    }

    public interface IEntity<TId> : IEntity
    {
        TId Id { get; init; }
    }
}


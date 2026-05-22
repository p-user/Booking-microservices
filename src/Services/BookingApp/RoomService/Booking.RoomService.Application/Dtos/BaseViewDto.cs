namespace Booking.RoomService.Application.Dtos
{
    public record BaseViewDto
    {
        public Guid Id { get; init; }
        public DateTime CreatedAt { get; init; }
        public string CreatedBy { get; init; }
        public DateTime LastUpdatedAt { get; init; }
        public string LastUpdatedBy { get; init; }
    }
}

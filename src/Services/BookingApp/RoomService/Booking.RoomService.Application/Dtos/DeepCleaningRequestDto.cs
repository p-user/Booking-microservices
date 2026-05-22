namespace Booking.RoomService.Application.Dtos
{
    public record DeepCleaningRequestDto(Guid RoomId, DateTime ScheduledAt, string? Notes = null, Guid? AssignedStaffId = null)
    {
        public Guid RoomId { get; set; }
    }
}

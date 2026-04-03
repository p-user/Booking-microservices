using Booking.RoomService.Domain.Enums;

namespace Booking.RoomService.Application.Dtos
{
    public record CreateRoomDto(
    string Number,
    int Floor,
    RoomType Type,
    int Capacity,
    decimal BasePrice,
    RoomAmenitiesDto? Amenities
);
}

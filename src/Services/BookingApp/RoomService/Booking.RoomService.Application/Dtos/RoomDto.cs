using Booking.RoomService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.RoomService.Application.Dtos
{
    public record RoomDto(string Number, int Floor,RoomType Type,int Capacity,decimal BasePrice,RoomAmenitiesDto? Amenities) : BaseViewDto;
}

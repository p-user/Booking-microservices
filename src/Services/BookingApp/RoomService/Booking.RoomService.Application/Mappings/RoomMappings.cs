using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Application.Features.Room;
using Booking.RoomService.Domain.Entities;
using Booking.RoomService.Domain.ValueObjects;
using Mapster;

namespace Booking.RoomService.Application.Mappings
{
    public class RoomMappings : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {

            config.NewConfig<UpdateRoomDto, Room>().IgnoreNullValues(true);
            config.NewConfig<RoomAmenitiesDto, RoomAmenities>().IgnoreNullValues(true);
        }
    }
}

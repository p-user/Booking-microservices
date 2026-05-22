using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Domain.ValueObjects;
using BookingRoomService.Infrastructure.Persistence;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using model = Booking.RoomService.Domain.Entities.Room;

namespace Booking.RoomService.Application.Features.Room
{

    public record CreateRoomCommand(CreateRoomDto Room) : ICommand<Guid>;
    public class CreateRoomCommandHandler(RoomServiceDbContext dbContext) : ICommandHandler<CreateRoomCommand, Guid>
    {
        public async Task<Guid> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var room =model.Create(request.Room.Number, request.Room.Floor, request.Room.Type, request.Room.Capacity, request.Room.BasePrice);


            // Handle amenities separately via behavior method
            if (request.Room.Amenities is not null)
            {
                var amenities = new RoomAmenities(
                    request.Room.Amenities.HasWifi,
                    request.Room.Amenities.HasTV,
                    request.Room.Amenities.HasMiniBar
                );
                room.UpdateAmenities(amenities);
            }

           // Add the room to the database context and save changes
            await dbContext.Rooms.AddAsync(room);
            await dbContext.SaveChangesAsync(cancellationToken);

            return room.Id;
        }
    }
}

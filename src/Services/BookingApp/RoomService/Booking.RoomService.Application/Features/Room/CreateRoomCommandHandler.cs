using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using BookingRoomService.Infrastructure.Persistence;
using model = Booking.RoomService.Domain.Entities.Room;

namespace Booking.RoomService.Application.Features.Room
{

    public record CreateRoomCommand(CreateRoomDto Room) : ICommand<Guid>;
    public class CreateRoomCommandHandler(RoomServiceDbContext dbContext) : ICommandHandler<CreateRoomCommand, Guid>
    {
        public async Task<Guid> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var room =model.Create(request.Room.Number, request.Room.Floor, request.Room.Type, request.Room.Capacity, request.Room.BasePrice);


            // Add the room to the database context and save changes
            await dbContext.Rooms.AddAsync(room);
            await dbContext.SaveChangesAsync(cancellationToken);

            return room.Id;
        }
    }
}

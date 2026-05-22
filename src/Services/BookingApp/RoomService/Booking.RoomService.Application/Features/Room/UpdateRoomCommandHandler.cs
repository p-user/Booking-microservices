using Booking.BuildingBlocks.Core.CQRS;
using BookingRoomService.Infrastructure.Persistence;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Booking.RoomService.Application.Features.Room
{
    public record UpdateRoomCommand(Guid Id, Dtos.UpdateRoomDto RoomDto) : ICommand<Guid>;
    public class UpdateRoomCommandHandler(IMapper _mapping, RoomServiceDbContext _context) : ICommandHandler<UpdateRoomCommand, Guid>
    {
        public async Task<Guid> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Rooms.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                throw new ArgumentException("Room not found.");
            }

            var amenities = _mapping.Map<Domain.ValueObjects.RoomAmenities>(request.RoomDto.Amenities);
            entity.Update(request.RoomDto.Number, request.RoomDto.Floor, request.RoomDto.Type, request.RoomDto.Capacity, request.RoomDto.BasePrice, amenities);

            await _context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}

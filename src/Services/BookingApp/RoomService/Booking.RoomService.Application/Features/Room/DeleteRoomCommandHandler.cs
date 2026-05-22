using Booking.BuildingBlocks.Core.CQRS;
using BookingRoomService.Infrastructure.Persistence;
using MediatR;

namespace Booking.RoomService.Application.Features.Room
{
    public record DeleteRoomCommand(Guid Id) : ICommand<Unit>;
    public class DeleteRoomCommandHandler(RoomServiceDbContext _context) : ICommandHandler<DeleteRoomCommand, Unit>
    {
        public async  Task<Unit> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Rooms.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null) {throw new ArgumentNullException(nameof(request));}

            _context.Rooms.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}

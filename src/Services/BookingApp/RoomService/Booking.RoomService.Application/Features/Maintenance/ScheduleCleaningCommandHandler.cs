using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Domain.Entities;
using Booking.RoomService.Domain.Enums;
using BookingRoomService.Infrastructure.Persistence;
using MediatR;

namespace Booking.RoomService.Application.Features.Maintenance
{

    public record ScheduleCleaningCommand(CleaningRequestDto Request) : ICommand<Guid>;
    public class ScheduleCleaningCommandHandler(RoomServiceDbContext roomServiceDbContext) : ICommandHandler<ScheduleCleaningCommand, Guid>
    {
        public async Task<Guid> Handle(ScheduleCleaningCommand request, CancellationToken cancellationToken)
        {
            var room = await roomServiceDbContext.Rooms.FindAsync(new object[] { request.Request.RoomId }, cancellationToken);
            if (room == null)
            {
                throw new ArgumentException("Room not found.");
            }

            if (room.Status == RoomStatus.Occupied)
            {
                throw new InvalidOperationException("Cannot schedule cleaning for an occupied room.");
            }

            var log = MaintenanceLog.ScheduleCleaning(room.Id, request.Request.ScheduledAt, request.Request.AssignedStaffId, request.Request.Notes);

            await roomServiceDbContext.MaintenanceLogs.AddAsync(log, cancellationToken);
            await roomServiceDbContext.SaveChangesAsync(cancellationToken);
            return log.Id;
        }
    }
}

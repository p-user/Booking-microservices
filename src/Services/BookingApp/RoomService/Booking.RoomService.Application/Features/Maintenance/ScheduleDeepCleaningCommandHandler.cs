using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Domain.Entities;
using BookingRoomService.Infrastructure.Persistence;

namespace Booking.RoomService.Application.Features.Maintenance
{

    public record ScheduleDeepCleaningCommand(DeepCleaningRequestDto Request) : ICommand<Guid>;
    public class ScheduleDeepCleaningCommandHandler(RoomServiceDbContext roomServiceDbContext) : ICommandHandler<ScheduleDeepCleaningCommand, Guid>
    {
        public async Task<Guid> Handle(ScheduleDeepCleaningCommand request, CancellationToken cancellationToken)
        {
            var room = await roomServiceDbContext.Rooms.FindAsync(new object[] { request.Request.RoomId }, cancellationToken);
            if (room == null) 
            { 
                throw new ArgumentNullException(nameof(request.Request.RoomId), $"Room with ID {request.Request.RoomId} not found.");
            }

            var deepcleaninglog = MaintenanceLog.ScheduleDeepCleaning(
                roomId: request.Request.RoomId,
                scheduledAt: request.Request.ScheduledAt,
                notes: request.Request.Notes,
                assignedStaffId: request.Request.AssignedStaffId
            );


            await roomServiceDbContext.MaintenanceLogs.AddAsync(deepcleaninglog, cancellationToken);
            await roomServiceDbContext.SaveChangesAsync(cancellationToken);
            return deepcleaninglog.Id;
        }
    }
}

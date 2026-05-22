using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Domain.Entities;
using BookingRoomService.Infrastructure.Persistence;

namespace Booking.RoomService.Application.Features.Maintenance
{
    public record ScheduleRepairCommand(RepairRequestDto RepairRequest) : ICommand<Guid>;
    public class ScheduleRepairCommandHandler(RoomServiceDbContext _context) : ICommandHandler<ScheduleRepairCommand, Guid>
    {
        public async Task<Guid> Handle(ScheduleRepairCommand request, CancellationToken cancellationToken)
        {

            var room = await _context.Rooms.FindAsync(new object[] { request.RepairRequest.RoomId }, cancellationToken);
            if (room == null) { throw new ArgumentNullException(nameof(request)); }

            var repairLog = MaintenanceLog.ScheduleRepair(room.Id, request.RepairRequest.ScheduledAt, request.RepairRequest.AssignedStaffId, request.RepairRequest.Notes);

            await _context.MaintenanceLogs.AddAsync(repairLog, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return repairLog.Id;
        }
    }
}

using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using BookingRoomService.Infrastructure.Persistence;

namespace Booking.RoomService.Application.Features.Maintenance
{

    public record UpdateMaintenanceStatusCommand(UpdateMaintenanceStatusDto dto) : ICommand<Guid>;
    public class UpdateMaintenanceStatusCommandHandler(RoomServiceDbContext roomServiceDbContext) : ICommandHandler<UpdateMaintenanceStatusCommand, Guid>
    {
        public async Task<Guid> Handle(UpdateMaintenanceStatusCommand request, CancellationToken cancellationToken)
        {
            var maintenanceLog = await roomServiceDbContext.MaintenanceLogs.FindAsync(new object[] { request.dto.logId }, cancellationToken);
            if (maintenanceLog == null)
                throw new ArgumentNullException(nameof(request.dto.logId), $"Maintenance log with ID {request.dto.logId} not found.");

            maintenanceLog.UpdateMaintenaceStatus(maintenanceLog, request.dto.Status,request.dto.Notes);
            roomServiceDbContext.MaintenanceLogs.Update(maintenanceLog);
            await roomServiceDbContext.SaveChangesAsync(cancellationToken);
            return maintenanceLog.Id;
        }
        
    }
}

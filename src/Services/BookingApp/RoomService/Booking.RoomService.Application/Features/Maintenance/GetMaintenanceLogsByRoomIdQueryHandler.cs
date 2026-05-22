using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using BookingRoomService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Booking.RoomService.Application.Features.Maintenance
{
    public record GetMaintenanceLogsByRoomIdQuery(Guid RoomId) : IQuery<List<MaintenanceLogDto>>;
    public class GetMaintenanceLogsByRoomIdQueryHandler(RoomServiceDbContext roomServiceDbContext) : IQueryHandler<GetMaintenanceLogsByRoomIdQuery, List<MaintenanceLogDto>>
    {
        public async Task<List<MaintenanceLogDto>> Handle(GetMaintenanceLogsByRoomIdQuery request, CancellationToken cancellationToken)
        {
            var logs = await roomServiceDbContext.MaintenanceLogs
                .Where(log => log.RoomId == request.RoomId)
                .Select(log => new MaintenanceLogDto
                {
                    Id = log.Id,
                    RoomId=log.RoomId,
                    MaintenanceType = log.Type.ToString(),
                    Status = log.Status.ToString(),
                    Notes = log.Notes,
                    AssignedStaffId = log.AssignedStaffId,
                    ScheduledAt = log.ScheduledAt,
                    StartedAt = log.StartedAt,
                    CompletedAt = log.CompletedAt   


                }).ToListAsync(cancellationToken);


            return logs;
        }
    }
}

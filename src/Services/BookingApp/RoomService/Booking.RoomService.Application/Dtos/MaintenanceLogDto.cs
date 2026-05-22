using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.RoomService.Application.Dtos
{
    public record MaintenanceLogDto() : BaseViewDto
    {
        public Guid RoomId { get; set; }
        public string? MaintenanceType { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        public Guid? AssignedStaffId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
    
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.RoomService.Application.Dtos
{
    public record CleaningRequestDto(Guid RoomId, DateTime ScheduledAt,string? Notes = null, Guid? AssignedStaffId = null)
    {
        public Guid RoomId { get; set; }
    }
        

}

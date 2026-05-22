using Booking.RoomService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.RoomService.Application.Dtos
{
    public record UpdateMaintenanceStatusDto(MaintenanceStatus Status, string Notes)
    {
            public Guid logId { get; set; }
    };
    
}

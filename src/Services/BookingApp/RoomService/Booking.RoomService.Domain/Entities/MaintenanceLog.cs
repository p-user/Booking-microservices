using Booking.BuildingBlocks.Core.DDD;
using Booking.RoomService.Domain.Enums;

namespace Booking.RoomService.Domain.Entities
{
    public class MaintenanceLog : Aggregate
    {
        public Guid RoomId { get; private set; }
        public MaintenanceType Type { get; private set; }       // Cleaning, Repair, Inspection
        public MaintenanceStatus Status { get; private set; }   // Scheduled, InProgress, Completed
        public string Notes { get; private set; }
        public Guid? AssignedStaffId { get; private set; }

        public DateTime ScheduledAt { get; private set; }
        public DateTime? StartedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private MaintenanceLog() { }

        public MaintenanceLog(Guid roomId, MaintenanceType type, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            Id = Guid.NewGuid();
            RoomId = roomId;
            Type = type;
            ScheduledAt = scheduledAt;
            AssignedStaffId = assignedStaffId;
            Notes = notes;
            Status = MaintenanceStatus.Scheduled;
        }

        public void Start()
        {
            if (Status != MaintenanceStatus.Scheduled)
                throw new InvalidOperationException("Only scheduled tasks can be started.");
            Status = MaintenanceStatus.InProgress;
            StartedAt = DateTime.UtcNow;
        }

        public void Complete(string notes = null)
        {
            if (Status != MaintenanceStatus.InProgress)
                throw new InvalidOperationException("Only in-progress tasks can be completed.");
            Status = MaintenanceStatus.Completed;
            CompletedAt = DateTime.UtcNow;
            if (notes != null) Notes = notes;
        }

        public void AssignStaff(Guid staffId) => AssignedStaffId = staffId;
    }
}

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

        private MaintenanceLog() { }

        public MaintenanceLog(Guid roomId, MaintenanceType type, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            Id = Guid.NewGuid();
            RoomId = roomId;
            Type = type;
            ScheduledAt = scheduledAt;
            Notes = notes;
            Status = MaintenanceStatus.Scheduled;
            if (assignedStaffId.HasValue)
            {
                AssignedStaffId = assignedStaffId;
            }
        }

             

        public void AssignStaff(Guid staffId) => AssignedStaffId = staffId;

        public static MaintenanceLog ScheduleCleaning(Guid roomId, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            var maintananceLog = new MaintenanceLog(roomId, MaintenanceType.Cleaning, scheduledAt, assignedStaffId, notes);
            return maintananceLog;
        }


        public static MaintenanceLog ScheduleRepair(Guid roomId, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            var maintananceLog = new MaintenanceLog(roomId, MaintenanceType.Repair, scheduledAt, assignedStaffId, notes);
            return maintananceLog;
        }


        public static MaintenanceLog ScheduleDeepCleaning(Guid roomId, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            var maintananceLog = new MaintenanceLog(roomId, MaintenanceType.DeepCleaning, scheduledAt, assignedStaffId, notes);
            return maintananceLog;
        }


        public static MaintenanceLog ScheduleInspection(Guid roomId, DateTime scheduledAt, Guid? assignedStaffId = null, string notes = null)
        {
            var maintananceLog = new MaintenanceLog(roomId, MaintenanceType.Inspection, scheduledAt, assignedStaffId, notes);
            return maintananceLog;
        }


        public MaintenanceLog UpdateMaintenaceStatus(MaintenanceLog log,MaintenanceStatus status, string notes = null)
        {
           
            switch (status) 
            { 
                case MaintenanceStatus.Scheduled when log.Status == MaintenanceStatus.Scheduled:
                    throw new InvalidOperationException("Already in this status!");
                case MaintenanceStatus.InProgress when log.Status == MaintenanceStatus.Scheduled:
                    log.Status = status;
                    log.StartedAt = DateTime.UtcNow;    
                    log.Notes = notes;
                    break;
                case MaintenanceStatus.Completed when log.Status == MaintenanceStatus.InProgress:
                    log.Status = status;
                    log.CompletedAt = DateTime.UtcNow;
                    log.Notes = notes;
                    break;
                case MaintenanceStatus.Scheduled when log.Status == MaintenanceStatus.InProgress:
                    throw new InvalidOperationException("Cannot update from in progress to scheduled again!");
                case MaintenanceStatus.Scheduled when log.Status == MaintenanceStatus.Completed:
                    throw new InvalidOperationException("Cannot update from in progress to scheduled again after being completed!");
                default:
                    throw new InvalidOperationException("Invalid maintenance status.");
            }

            return log;
        }



    }
}

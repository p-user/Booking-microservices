using Booking.BuildingBlocks.Core.DDD;
using Booking.RoomService.Domain.Enums;
using Booking.RoomService.Domain.ValueObjects;

namespace Booking.RoomService.Domain.Entities
{
   public class Room : Aggregate
    {
        // Basic Info
        public string Number { get; private set; }          
        public int Floor { get; private set; }

        // Classification
        public RoomType Type { get; private set; }          // Single, Double, Suite
        public int Capacity { get; private set; }           // Max guests

        // Status
        public RoomStatus Status { get; private set; }      // Available, Occupied, Cleaning, Maintenance

        // Pricing
        public decimal BasePrice { get; private set; }

        // Features
        
        public RoomAmenities Amenities { get; private set; }
        

        // Housekeeping / Maintenance
        public DateTime? LastCleanedAt { get; private set; }
        public DateTime? LastMaintenanceAt { get; private set; }

        // Audit
        public bool Active { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Room() { }

        public static Room Create(string number, int floor, RoomType type, int capacity, decimal basePrice)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Room number is required.");
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be at least 1.");
            if (basePrice < 0)
                throw new ArgumentException("Base price cannot be negative.");

            return new Room
            {
                Id = Guid.NewGuid(),
                Number = number,
                Floor = floor,
                Type = type,
                Capacity = capacity,
                BasePrice = basePrice,

                Status = RoomStatus.Available,
                Active = true,
                CreatedAt = DateTime.UtcNow

            };
        
        }

        // Behavior methods
        public void MarkOccupied()
        {
            if (Status != RoomStatus.Available)
                throw new InvalidOperationException($"Cannot occupy a room with status: {Status}");
            Status = RoomStatus.Occupied;
            //AddDomainEvent(new RoomOccupiedEvent(Id, Number));
        }

        public void MarkCleaning()
        {
            if (Status != RoomStatus.Occupied)
                throw new InvalidOperationException("Only occupied rooms need cleaning.");
            Status = RoomStatus.Cleaning;
        }

        public void MarkCleaned()
        {
            if (Status != RoomStatus.Cleaning)
                throw new InvalidOperationException("Room is not in cleaning state.");
            LastCleanedAt = DateTime.UtcNow;
            Status = RoomStatus.Available;
            //AddDomainEvent(new RoomCleanedEvent(Id, Number, LastCleanedAt.Value));
        }
       

        public void MarkAvailable() => Status = RoomStatus.Available;



        public void MarkMaintenance()
        {
            if (Status == RoomStatus.Occupied)
                throw new InvalidOperationException("Cannot set an occupied room to maintenance.");
            Status = RoomStatus.Maintenance;
            LastMaintenanceAt = DateTime.UtcNow;
            //AddDomainEvent(new RoomMaintenanceStartedEvent(Id, Number));
        }


        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
            {
                throw new ArgumentException("Base price cannot be negative.");
            }
            BasePrice = newPrice;
        }


        public void UpdateAmenities(RoomAmenities amenities)
        {

            Amenities = amenities;
            
        }

        public void Deactivate()
        {
            Active = false;
            //AddDomainEvent(new RoomDeactivatedEvent(Id, Number));
        }


        public void Update(string number, int floor,RoomType type, int capacity,  decimal basePrice, RoomAmenities amenities)
        {
            if (!Active)
                throw new InvalidOperationException("Cannot update an inactive room.");

            if (Status == RoomStatus.Occupied)
                throw new InvalidOperationException("Cannot update a room while it is occupied.");

            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Room number is required.");

            if (capacity <= 0)
                throw new ArgumentException("Capacity must be at least 1.");
            
            if (Number != number)
                Number = number;

            Floor = floor;
            Type = type;
            Capacity = capacity;
           
            if(BasePrice != basePrice)
            {
                UpdatePrice(basePrice);
            }   

            if(Amenities != amenities)
            {
                UpdateAmenities(amenities);
            }
        }
    }
}

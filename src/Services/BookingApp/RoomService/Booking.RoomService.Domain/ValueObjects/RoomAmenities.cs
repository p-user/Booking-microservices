using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.RoomService.Domain.ValueObjects
{
    public class RoomAmenities
    {
        public bool HasBalcony { get; }
        public bool HasSeaView { get; }
        public bool HasAirConditioning { get; }
        public bool HasMiniBar { get; }
        public bool HasJacuzzi { get; }
        public bool HasKitchenette { get; }
        public bool HasWifi { get; }

        public RoomAmenities(bool hasBalcony = false,bool hasSeaView = false,bool hasAirConditioning = false,bool hasMiniBar = false,bool hasJacuzzi = false,bool hasKitchenette = false,bool hasWifi = true)
        {
            HasBalcony = hasBalcony;
            HasSeaView = hasSeaView;
            HasAirConditioning = hasAirConditioning;
            HasMiniBar = hasMiniBar;
            HasJacuzzi = hasJacuzzi;
            HasKitchenette = hasKitchenette;
            HasWifi = hasWifi;
        }
    }
}

using Booking.BuildingBlocks.Core.Data;
using Booking.MultiTenancy.Core;
using Booking.MultiTenancy.EFCore;
using Booking.RoomService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingRoomService.Infrastructure.Persistence
{
    public class RoomServiceDbContext : DbContext, IDbContext
    {
        private readonly ITenantContext _tenantContext;

        public RoomServiceDbContext(DbContextOptions<RoomServiceDbContext> options, ITenantContext tenantContext) : base(options) { _tenantContext = tenantContext; }
        {
          
        }



        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<MaintenanceLog> MaintenanceLogs => Set<MaintenanceLog>();




        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {

            //temp solution for value objects,
            //TODO: to be replaced with proper configuration later
            modelBuilder.Entity<Room>(builder =>
            {
                builder.OwnsOne(r => r.Amenities, amenities =>
                {
                    amenities.Property(a => a.HasBalcony).HasColumnName("HasBalcony");
                    amenities.Property(a => a.HasSeaView).HasColumnName("HasSeaView");
                    amenities.Property(a => a.HasAirConditioning).HasColumnName("HasAirConditioning");
                    amenities.Property(a => a.HasMiniBar).HasColumnName("HasMiniBar");
                    amenities.Property(a => a.HasJacuzzi).HasColumnName("HasJacuzzi");
                    amenities.Property(a => a.HasKitchenette).HasColumnName("HasKitchenette");
                    amenities.Property(a => a.HasWifi).HasColumnName("HasWifi");
                });
            });
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyTenantFilters(_tenantContext);
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        }
    }
}

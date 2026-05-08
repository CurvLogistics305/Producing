using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Deliveries
{
    public class DeliveryLocationConfiguration : IEntityTypeConfiguration<DeliveryLocation>
    {
        public void Configure(EntityTypeBuilder<DeliveryLocation> builder)
        {
            // Primary Key
            builder.HasKey(dl => dl.DeliveryLocationId);

            // Property Configurations
            builder.Property(dl => dl.GlobalShipLocationId)
                   .IsRequired(); // Assuming GlobalShipLocationId is mandatory

            builder.Property(dl => dl.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Assuming Name is mandatory with a maximum length
                                       // Foreign key relationship with Location
            builder.HasOne(dl => dl.Location)
                .WithMany()
                .HasForeignKey(dl => dl.LocationId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes if Location is deleted

            // Collection configuration for ProductDeliveryLocation
            builder.HasMany(dl => dl.ProductDeliveryLocations)
                .WithOne(pdl => pdl.DeliveryLocation)
                .HasForeignKey(pdl => pdl.DeliveryLocationId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if DeliveryLocation is deleted
        }
    }
}

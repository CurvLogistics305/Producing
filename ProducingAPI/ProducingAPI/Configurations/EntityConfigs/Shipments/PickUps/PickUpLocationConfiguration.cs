using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.PickUps
{
    public class PickUpLocationConfiguration : IEntityTypeConfiguration<PickUpLocation>
    {
        public void Configure(EntityTypeBuilder<PickUpLocation> builder)
        {
            // Primary Key
            builder.HasKey(pu => pu.PickUpLocationId);

            // Property Configurations
            builder.Property(pu => pu.GlobalShipLocationId)
                   .IsRequired(); // Assuming GlobalShipLocationId is mandatory

            builder.Property(pu => pu.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Assuming Name is mandatory with a maximum length

            // Foreign key relationship with Location
            builder.HasOne(p => p.Location)
                .WithMany()
                .HasForeignKey(p => p.LocationId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes if Location is deleted

            // Collection configuration for ProductPickUpLocation
            builder.HasMany(p => p.ProductPickUpLocations)
                .WithOne(ppl => ppl.PickUpLocation)
                .HasForeignKey(ppl => ppl.PickUpLocationId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if PickUpLocation is deleted
        }
    }
}

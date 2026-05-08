using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class ShipmentStatusConfiguration : IEntityTypeConfiguration<ShipmentStatus>
    {
        public void Configure(EntityTypeBuilder<ShipmentStatus> builder)
        {
            // Primary Key
            builder.HasKey(ss => ss.ShipmentStatusId);

            // Property Configurations
            builder.Property(ss => ss.StatusCode)
                   .IsRequired() // Assuming StatusCode is mandatory
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(ss => ss.Notes)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(ss => ss.Description)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(ss => ss.Category)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(ss => ss.NextLocationType)
                   .HasMaxLength(100); // Optional with a maximum length

            // Foreign Key Configurations
            //builder.HasOne(ss => ss.Location)
            //       .WithMany()
            //       .HasForeignKey(ss => ss.LocationId)
            //       .OnDelete(DeleteBehavior.NoAction); // Prevent cascading deletions

            //builder.HasOne(ss => ss.NextLocation)
            //       .WithMany()
            //       .HasForeignKey(ss => ss.NextLocationId)
            //       .OnDelete(DeleteBehavior.NoAction); // Prevent cascading deletions
            // Collection of Locations
            builder.HasMany(ss => ss.Locations)
                   .WithOne()
                   .OnDelete(DeleteBehavior.NoAction); // Assuming Locations are deleted with ShipmentStatus

            //builder.HasOne(ss => ss.StatusDate)
            //       .WithMany()
            //       .HasForeignKey(ss => ss.StatusDateId)
            //       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            //builder.HasOne(ss => ss.DeliveredDate)
            //       .WithMany()
            //       .HasForeignKey(ss => ss.DeliveredDateId)
            //       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            //builder.HasOne(ss => ss.DispatchedDate)
            //       .WithMany()
            //       .HasForeignKey(ss => ss.DispatchedDateId)
            //       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(ss => ss.RunningLate)
                   .WithMany()
                   .HasForeignKey(ss => ss.RunningLateId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasMany(ss => ss.ShipmentStartDates)
                   .WithOne()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;

namespace ProducingAPI.Configurations.EntityConfigs.Locations
{
    public class LocationInfoConfiguration : IEntityTypeConfiguration<LocationInfo>
    {
        public void Configure(EntityTypeBuilder<LocationInfo> builder)
        {
            // Primary key
            builder.HasKey(li => li.LocationInfoId);

            // Relationship with Location (One-to-One)
            builder.HasOne(li => li.Location)
                   .WithMany()
                   .HasForeignKey(li => li.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of Location if referenced

            // Relationship with Appointment (One-to-One)
            builder.HasOne(li => li.Appointment)
                   .WithMany()
                   .HasForeignKey(li => li.AppointmentId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);  // Deleting LocationInfo cascades to Appointment
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Drivers
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            // Primary Key
            builder.HasKey(d => d.DriverId);

            // Property Configurations
            builder.Property(d => d.SendInvite)
                   .IsRequired(); // Assuming SendInvite is mandatory

            builder.Property(d => d.TrackingMethod)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(d => d.SegmentId)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(d => d.DriverAssignmentStatus)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(d => d.DriverAssignmentId)
                   .IsRequired(); // Assuming DriverAssignmentId is mandatory

            // Foreign Key Configurations
            builder.HasOne(d => d.ContactInfo)
                   .WithMany()
                   .HasForeignKey(d => d.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(d => d.Invitation)
                   .WithMany()
                   .HasForeignKey(d => d.InvitationId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

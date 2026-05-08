using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class OriginalAppointmentDateConfiguration : IEntityTypeConfiguration<OriginalAppointmentDate>
    {
        public void Configure(EntityTypeBuilder<OriginalAppointmentDate> builder)
        {
            // Primary Key
            builder.HasKey(o => o.OriginalAppointmentDateId);

            // Property Configurations
            builder.Property(o => o.SchedulingType)
                   .HasMaxLength(100); // Assuming SchedulingType is optional with a maximum length

            // Foreign Key Configuration
            builder.HasOne(o => o.Appointment)
                   .WithMany()
                   .HasForeignKey(o => o.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

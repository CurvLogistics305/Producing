using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class PlannedAppointmentDateConfiguration : IEntityTypeConfiguration<PlannedAppointmentDate>
    {
        public void Configure(EntityTypeBuilder<PlannedAppointmentDate> builder)
        {
            // Primary Key
            builder.HasKey(pad => pad.PlannedAppointmentDateId);

            // Property Configurations
            builder.Property(pad => pad.SchedulingType)
                   .HasMaxLength(100); // Assuming SchedulingType is optional with a maximum length

            // Foreign Key Configuration
            builder.HasOne(pad => pad.AppointmentRange)
                   .WithMany()
                   .HasForeignKey(pad => pad.AppointmentRangeId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

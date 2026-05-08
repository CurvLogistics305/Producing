using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class PlannedDateConfiguration : IEntityTypeConfiguration<PlannedDate>
    {
        public void Configure(EntityTypeBuilder<PlannedDate> builder)
        {
            // Primary Key
            builder.HasKey(pd => pd.PlannedDateId);

            // Property Configurations
            builder.Property(pd => pd.SchedulingType)
                   .HasMaxLength(100); // Assuming SchedulingType is optional with a maximum length

            // Foreign Key Configuration
            builder.HasOne(pd => pd.Appointment)
                   .WithMany()
                   .HasForeignKey(pd => pd.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

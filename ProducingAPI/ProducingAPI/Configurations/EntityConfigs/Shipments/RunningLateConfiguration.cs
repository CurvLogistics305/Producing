using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class RunningLateConfiguration : IEntityTypeConfiguration<RunningLate>
    {
        public void Configure(EntityTypeBuilder<RunningLate> builder)
        {
            // Primary Key
            builder.HasKey(rl => rl.RunningLateId);

            // Property Configurations
            builder.Property(rl => rl.LateType)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(rl => rl.LateDuration)
                   .IsRequired(); // Assuming LateDuration is mandatory

            builder.Property(rl => rl.LateDurationString)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationType)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationEta)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationTimeZone)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationName)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationEtaDate)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationAppointmentDate)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(rl => rl.NextLocationAppointment)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(rl => rl.IsApproachingLate)
                   .IsRequired(); // Assuming IsApproachingLate is mandatory

            builder.Property(rl => rl.StatusKey)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(rl => rl.LastUpdatedOn)
                   .HasMaxLength(100); // Optional with a maximum length

            // Foreign Key Configurations
            builder.HasOne(rl => rl.NextLocation)
                   .WithMany()
                   .HasForeignKey(rl => rl.NextLocationId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(rl => rl.LateThresholds)
                   .WithMany()
                   .HasForeignKey(rl => rl.LateThresholdId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}

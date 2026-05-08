using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Thresholds
{
    public class LateThresholdConfiguration : IEntityTypeConfiguration<LateThreshold>
    {
        public void Configure(EntityTypeBuilder<LateThreshold> builder)
        {
            // Primary Key
            builder.HasKey(lt => lt.LateThresholdId);

            // Foreign Key Configurations
            builder.HasOne(lt => lt.Approaching)
                   .WithMany()
                   .HasForeignKey(lt => lt.ApproachingThresholdId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(lt => lt.Running)
                   .WithMany()
                   .HasForeignKey(lt => lt.RunningThresholdId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}

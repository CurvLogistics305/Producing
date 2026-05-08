using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Thresholds
{
    public class ThresholdConfiguration : IEntityTypeConfiguration<Threshold>
    {
        public void Configure(EntityTypeBuilder<Threshold> builder)
        {
            // Primary Key
            builder.HasKey(t => t.ThresholdId);

            // Property Configurations
            builder.Property(t => t.IsEnabled)
                   .IsRequired(); // Assuming IsEnabled is mandatory

            builder.Property(t => t.Value)
                   .IsRequired(); // Assuming Value is mandatory
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class StopLevelFragmentDistanceConfiguration : IEntityTypeConfiguration<StopLevelFragmentDistance>
    {
        public void Configure(EntityTypeBuilder<StopLevelFragmentDistance> builder)
        {
            // Primary Key
            builder.HasKey(slfd => slfd.StopLevelFragmentDistanceId);

            // Property Configurations
            builder.Property(slfd => slfd.Value)
                   .IsRequired(); // Assuming Value is mandatory

            builder.Property(slfd => slfd.Units)
                   .IsRequired()
                   .HasMaxLength(50); // Assuming Units is mandatory with a maximum length
        }
    }
}

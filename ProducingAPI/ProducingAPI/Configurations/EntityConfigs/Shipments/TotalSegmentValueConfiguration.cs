using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class TotalSegmentValueConfiguration : IEntityTypeConfiguration<TotalSegmentValue>
    {
        public void Configure(EntityTypeBuilder<TotalSegmentValue> builder)
        {
            // Primary Key
            builder.HasKey(tsv => tsv.TotalSegmentValueId);

            // Property Configurations
            builder.Property(tsv => tsv.Sync)
                   .IsRequired(); // Assuming Sync is mandatory

            builder.Property(tsv => tsv.Currency)
                   .HasMaxLength(10)  // Optional with a maximum length (e.g., USD, EUR)
                   .IsRequired(false); // Optional

            builder.Property(tsv => tsv.Value)
                   .IsRequired(); // Assuming Value is mandatory
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class WeightConfiguration : IEntityTypeConfiguration<Weight>
    {
        public void Configure(EntityTypeBuilder<Weight> builder)
        {
            // Primary Key
            builder.HasKey(w => w.WeightId);

            // Property Configurations
            builder.Property(w => w.WeightType)
                   .IsRequired()
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(w => w.Net)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)"); // Assuming decimal precision

            builder.Property(w => w.Gross)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)"); // Assuming decimal precision

            builder.Property(w => w.Unit)
                   .IsRequired()
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(w => w.Amount)
                   .IsRequired(); // Assuming Amount is mandatory
        }
    }
}

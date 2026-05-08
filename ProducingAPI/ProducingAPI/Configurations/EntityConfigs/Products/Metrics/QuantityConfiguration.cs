using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class QuantityConfiguration : IEntityTypeConfiguration<Quantity>
    {
        public void Configure(EntityTypeBuilder<Quantity> builder)
        {
            builder.Property(q => q.Amount)
                   .HasColumnType("decimal(18,2)");
        }
    }
}

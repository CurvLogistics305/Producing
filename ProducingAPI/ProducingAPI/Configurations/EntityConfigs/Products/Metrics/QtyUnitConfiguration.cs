using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class QtyUnitConfiguration : IEntityTypeConfiguration<QtyUnit>
    {
        public void Configure(EntityTypeBuilder<QtyUnit> builder)
        {
            // Configure the primary key
            builder.HasKey(qu => qu.QtyUnitId);

            // Configure the Key property
            builder.Property(qu => qu.Key)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(qu => qu.Value)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Value
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class UnitConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            // Configure the primary key
            builder.HasKey(u => u.UnitId);

            // Configure the Key property
            builder.Property(u => u.Key)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(u => u.Value)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Value
        }
    }
}

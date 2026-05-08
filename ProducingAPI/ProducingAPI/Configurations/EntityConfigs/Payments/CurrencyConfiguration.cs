using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            // Configure the primary key
            builder.HasKey(c => c.CurrencyId);

            // Configure the Key property
            builder.Property(c => c.Key)
                .IsRequired()
                .HasMaxLength(10); // Optionally set a max length for Key (currency codes are typically short)

            // Configure the Value property
            builder.Property(c => c.Value)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Value
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class AllowedCurrencyConfiguration : IEntityTypeConfiguration<AllowedCurrency>
    {
        public void Configure(EntityTypeBuilder<AllowedCurrency> builder)
        {
            // Primary Key
            builder.HasKey(ac => ac.AllowedCurrencyId);

            // Property Configurations
            builder.Property(ac => ac.Key)
                   .IsRequired();

            builder.Property(ac => ac.Value)
                   .IsRequired()
                   .HasMaxLength(3);

            builder.Property(ac => ac.DisplayName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(ac => ac.DefaultCurrency)
                   .IsRequired();

            // Optional: Adding indexes
            builder.HasIndex(ac => ac.Value).IsUnique();
            builder.HasIndex(ac => ac.Key).IsUnique();

            // Configure relationship with Customer
            builder.HasOne(ac => ac.Customer)
                   .WithMany(c => c.AllowedCurrencies) // Link Customer's collection to AllowedCurrency
                   .HasForeignKey(ac => ac.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade); // Delete AllowedCurrency when Customer is deleted
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            // Primary Key
            builder.HasKey(pm => pm.PaymentMethodId);

            // Property Configurations
            builder.Property(pm => pm.PaymentMethodId)
                   .HasMaxLength(50); // Assuming PaymentMethodId is a string with a maximum length

            builder.Property(pm => pm.PaymentType)
                   .HasMaxLength(100); // Assuming PaymentType is optional with a maximum length

            builder.Property(pm => pm.PayTo)
                   .HasMaxLength(200); // Assuming PayTo is optional with a maximum length

            builder.Property(pm => pm.BankName)
                   .HasMaxLength(200); // Assuming BankName is optional with a maximum length

            builder.Property(pm => pm.RoutingNumber)
                   .IsRequired(); // Assuming RoutingNumber is mandatory

            builder.Property(pm => pm.AccountNumber)
                   .IsRequired(); // Assuming AccountNumber is mandatory

            builder.Property(pm => pm.Factor)
                   .HasMaxLength(100); // Assuming Factor is optional with a maximum length

            builder.Property(pm => pm.AccountType)
                   .HasMaxLength(100); // Assuming AccountType is optional with a maximum length

            builder.Property(pm => pm.Deleted)
                   .IsRequired(); // Assuming Deleted is mandatory

            builder.Property(pm => pm.Currency)
                   .HasMaxLength(10); // Assuming Currency is optional with a maximum length

            // Foreign Key Configuration
            builder.HasOne(pm => pm.Address)
                   .WithMany()
                   .HasForeignKey(pm => pm.AddressId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

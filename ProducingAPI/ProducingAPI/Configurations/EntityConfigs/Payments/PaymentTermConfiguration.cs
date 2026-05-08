using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class PaymentTermConfiguration : IEntityTypeConfiguration<PaymentTerm>
    {
        public void Configure(EntityTypeBuilder<PaymentTerm> builder)
        {
            // Primary Key
            builder.HasKey(pt => pt.PaymentTermId);

            // Property Configurations
            builder.Property(pt => pt.Name)
                   .HasMaxLength(200); // Assuming Name is optional with a maximum length

            builder.Property(pt => pt.Terms)
                   .IsRequired()  // Assuming Terms is mandatory
                   .HasMaxLength(500); // Adjust length based on your requirements

            builder.Property(pt => pt.PaymentTermType)
                   .HasMaxLength(100); // Assuming PaymentTermType is optional with a maximum length

            builder.Property(pt => pt.Default)
                   .IsRequired(); // Assuming Default is mandatory

            builder.Property(pt => pt.DaysToPay)
                   .IsRequired(); // Assuming DaysToPay is mandatory

            builder.Property(pt => pt.Category)
                   .HasMaxLength(100); // Assuming Category is optional with a maximum length

            builder.Property(pt => pt.Deleted)
                   .IsRequired(); // Assuming Deleted is mandatory

            builder.Property(pt => pt.Active)
                   .IsRequired(); // Assuming Active is mandatory

            // Foreign Key Configuration
            builder.HasOne(pt => pt.PaymentMethod)
                   .WithMany()
                   .HasForeignKey(pt => pt.PaymentMethodId)
                   .OnDelete(DeleteBehavior.Restrict); 

            // Configuring the one-to-many relationship (PaymentTerm to Billing)
            builder.HasMany(pt => pt.Billings)  // Configuring the inverse relationship
                   .WithOne(b => b.PayTerms) // With a single Billing entity per PaymentTerm
                   .HasForeignKey(b => b.PaymentTermId)  // The foreign key in the Billing entity
                   .OnDelete(DeleteBehavior.Restrict);  // Or any other delete behavior you prefer
        }
    }
}

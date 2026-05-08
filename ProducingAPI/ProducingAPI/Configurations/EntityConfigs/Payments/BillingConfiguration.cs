using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class BillingConfiguration : IEntityTypeConfiguration<Billing>
    {
        public void Configure(EntityTypeBuilder<Billing> builder)
        {
            // Primary Key
            builder.HasKey(b => b.BillingId);

            // Property Configurations

            // Configuring ToName property
            builder.Property(b => b.ToName)
                   .HasMaxLength(100); // Adjust length based on your needs

            // Configuring CreditLimit property
            builder.Property(b => b.CreditLimit)
                   .HasColumnType("decimal(18,2)"); // Adjust precision and scale as needed

            // Configuring ThirdParty property
            builder.Property(b => b.ThirdParty)
                   .IsRequired(); // Assuming this is required

            // Configuring CareOf property
            builder.Property(b => b.CareOf)
                   .HasMaxLength(100); // Adjust length based on your needs

            // Configuring Instructions property
            builder.Property(b => b.Instructions)
                   .HasMaxLength(500); // Adjust length based on your needs

            // Configuring CustomerPaysUnloading property
            builder.Property(b => b.CustomerPaysUnloading)
                   .IsRequired(); // Assuming this is required

            // Configuring Deleted property
            builder.Property(b => b.Deleted)
                   .IsRequired(); // Assuming this is required

            // Relationships

            // PaymentTerm relationship (one-to-one)
            builder.HasOne(b => b.PayTerms)
                   .WithMany(pt => pt.Billings) // Configure PaymentTerm to have many Billings
                   .HasForeignKey(b => b.PaymentTermId)
                   .OnDelete(DeleteBehavior.Restrict);

            // BillingAddress relationship (one-to-one)
            builder.HasOne(b => b.BillingAddress)
                   .WithMany() // Assuming Address can be associated with multiple Billings; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(b => b.BillingAddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            // BillingPhone relationship (one-to-one)
            builder.HasOne(b => b.BillingPhone)
                   .WithMany() // Assuming Phone can be associated with multiple Billings; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(b => b.BillingPhoneId)
                   .OnDelete(DeleteBehavior.Restrict);

            // BillingContact relationship (one-to-one)
            builder.HasOne(b => b.BillingContact)
                   .WithMany() // Assuming CustomerContact can be associated with multiple Billings; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(b => b.BillingContactId)
                   .OnDelete(DeleteBehavior.Restrict);

            // BillingEmail relationship (no cascade delete)
            builder.HasOne(b => b.BillingEmail)
                   .WithMany() // Assuming an Email can be related to multiple Billings
                   .HasForeignKey(b => b.BillingEmailId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent cascading delete

            // Customer Relationship
            builder.HasOne(b => b.Customer)
                   .WithMany(c => c.Billings) // Explicitly reference Billings collection in Customer
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade); // Align with CustomerConfig
        }
    }
}

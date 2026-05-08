using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CustomerConfiguration : BaseEntityConfiguration<Customer>//, IEntityTypeConfiguration<Customer>
    {
        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            base.Configure(builder);

            // Configuring relationship with CustomerRoles
            builder.HasMany(c => c.CustomerRoles)
                   .WithOne(cr => cr.Customer)
                   .HasForeignKey(cr => cr.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Configuring relationship with CustomerStatus
            builder.HasOne(c => c.CustomerStatus)
                   .WithMany()
                   .HasForeignKey(c => c.CustomerStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring relationship with ParentAccount
            builder.HasOne(c => c.ParentAccount)
                   .WithMany()
                   .HasForeignKey(c => c.ParentAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring one-to-many relationships
            builder.HasMany(c => c.Commissions)
                   .WithOne(co => co.Customer) // Link Customer to Commission
                   .HasForeignKey(co => co.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with CustomerGroup (One-to-Many)
            builder.HasMany(c => c.CustomerGroups)
                   .WithOne(cg => cg.Customer)
                   .HasForeignKey(cg => cg.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Billings)
                   .WithOne(b => b.Customer) // Explicitly reference Customer navigation property in Billing
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with AllowedCurrencies
            builder.HasMany(c => c.AllowedCurrencies)
                   .WithOne(ac => ac.Customer) // Properly reference the navigation property
                   .HasForeignKey(ac => ac.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade); // Delete currencies when customer is deleted
        }
    }
}

//NOTE: MIGHT HAVE TO UNCOMMENT THESE 2 later
//builder.HasIndex(c => c.CustomerPO).IsUnique();
//builder.HasIndex(c => c.Name).IsUnique();
//builder.HasIndex(c => c.TaxId).IsUnique();

// Configuring relationship with CustomerContact
//builder.HasOne(c => c.Contact)
//       .WithMany()
//       .HasForeignKey(c => c.CustomerContactId)
//       .OnDelete(DeleteBehavior.Restrict);

// Configuring relationship with CustomerOwner
//builder.HasOne(c => c.ContactOwner)
//       .WithMany()
//       .HasForeignKey(c => c.ContactOwnerId)
//       .OnDelete(DeleteBehavior.Restrict);

// Configuring relationship with ContactInfo
//builder.HasOne(c => c.ContactInfo)
//       .WithMany()
//       .HasForeignKey(c => c.ContactInfoId)
//       .OnDelete(DeleteBehavior.Restrict);
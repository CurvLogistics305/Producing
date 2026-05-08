using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CommissionConfiguration : IEntityTypeConfiguration<Commission>
    {
        public void Configure(EntityTypeBuilder<Commission> builder)
        {
            // Primary Key
            builder.HasKey(c => c.CommissionId);

            // Property Configurations

            // Configuring CommissionValue property
            builder.Property(c => c.CommissionValue)
                   .HasColumnType("decimal(18,2)") // Adjust precision and scale as needed
                   .IsRequired(); // Assuming CommissionValue is required

            // Configuring Deleted property
            builder.Property(c => c.Deleted)
                   .IsRequired(); // Assuming Deleted is required

            // Relationships

            // CommissionUser relationship (one-to-many or one-to-one depending on your model)
            builder.HasOne(c => c.User)
                   .WithMany() // Assuming one CommissionUser can be associated with multiple Commissions; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(c => c.CommissionUserId)
                   .OnDelete(DeleteBehavior.Restrict); // Use Restrict or SetNull depending on desired behavior

            // Configure relationship to Customer
            builder.HasOne(c => c.Customer)
                   .WithMany(cu => cu.Commissions) // Link Customer to its Commissions
                   .HasForeignKey(c => c.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade); // Commissions should be deleted when Customer is deleted
        }
    }
}

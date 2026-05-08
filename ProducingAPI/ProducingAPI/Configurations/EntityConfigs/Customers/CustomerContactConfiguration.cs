using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
    {
        public void Configure(EntityTypeBuilder<CustomerContact> builder)
        {
            // Primary Key
            builder.HasKey(cc => cc.CustomerContactId);

            // Property Configurations

            // Configuring Name property
            builder.Property(cc => cc.Name)
                   .IsRequired() // Assuming Name is required
                   .HasMaxLength(100); // Adjust length based on your needs

            // Relationships
            builder.HasOne(cc => cc.Customer)
               .WithMany(c => c.CustomerContacts)
               .HasForeignKey(cc => cc.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

            // ContactInfo relationship (one-to-one)
            builder.HasOne(cc => cc.ContactInfo)
                   .WithMany() // Assuming ContactInfo can be associated with multiple CustomerContacts; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(cc => cc.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict); // Use Restrict or SetNull depending on desired behavior
        }
    }
}

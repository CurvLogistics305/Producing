using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CommissionUserConfiguration : IEntityTypeConfiguration<CommissionUser>
    {
        public void Configure(EntityTypeBuilder<CommissionUser> builder)
        {
            // Primary Key
            builder.HasKey(cu => cu.CommissionUserId);

            // Property Configurations

            // Configuring Name property
            builder.Property(cu => cu.Name)
                   .IsRequired() // Assuming Name is required
                   .HasMaxLength(100); // Adjust length based on your needs
        }
    }
}

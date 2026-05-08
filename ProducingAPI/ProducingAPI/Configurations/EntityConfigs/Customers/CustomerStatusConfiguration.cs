using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CustomerStatusConfiguration : IEntityTypeConfiguration<CustomerStatus>
    {
        public void Configure(EntityTypeBuilder<CustomerStatus> builder)
        {
            // Primary Key
            builder.HasKey(cs => cs.CustomerStatusId);

            // Property Configurations
            builder.Property(cs => cs.Notes)
                   .HasMaxLength(500);

            builder.Property(cs => cs.StatusName)
                   .IsRequired(false)
                   .HasMaxLength(1000);
        }
    }
}

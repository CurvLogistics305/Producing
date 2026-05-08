using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CustomerCustomerRoleConfiguration : IEntityTypeConfiguration<CustomerCustomerRole>
    {
        public void Configure(EntityTypeBuilder<CustomerCustomerRole> builder)
        {
            builder.HasKey(x => new { x.CustomerId, x.CustomerRoleId });

            builder.HasOne(x => x.Customer)
                   .WithMany(c => c.CustomerRoles)
                   .HasForeignKey(x => x.CustomerId);

            builder.HasOne(x => x.Role)
                   .WithMany(r => r.CustomerRoles)
                   .HasForeignKey(x => x.CustomerRoleId);
        }
    }
}

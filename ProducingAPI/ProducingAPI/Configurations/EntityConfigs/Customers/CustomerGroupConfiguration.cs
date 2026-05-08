using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Configurations.EntityConfigs.Customers
{
    public class CustomerGroupConfiguration : IEntityTypeConfiguration<CustomerGroup>
    {
        public void Configure(EntityTypeBuilder<CustomerGroup> builder)
        {
            // Composite primary key for CustomerGroup
            builder.HasKey(cg => new { cg.CustomerId, cg.GroupId });

            // Relationship with Customer
            builder.HasOne(cg => cg.Customer)
                   .WithMany(c => c.CustomerGroups)
                   .HasForeignKey(cg => cg.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Group
            builder.HasOne(cg => cg.Group)
                   .WithMany(g => g.CustomerGroups)
                   .HasForeignKey(cg => cg.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Example of an extra field
            builder.Property(cg => cg.AssignedOn)
                   .IsRequired();
        }
    }
}

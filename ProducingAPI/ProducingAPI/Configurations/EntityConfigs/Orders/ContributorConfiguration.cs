using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class ContributorConfiguration : IEntityTypeConfiguration<Contributor>
    {
        public void Configure(EntityTypeBuilder<Contributor> builder)
        {
            // Primary Key
            builder.HasKey(c => c.ContributorId);

            // Property Configurations
            builder.Property(c => c.Name)
                   .IsRequired()  // Assuming Name is mandatory
                   .HasMaxLength(200); // Adjust length based on your requirements

            builder.Property(c => c.Title)
                   .HasMaxLength(100); // Assuming Title is optional with a maximum length
        }
    }
}

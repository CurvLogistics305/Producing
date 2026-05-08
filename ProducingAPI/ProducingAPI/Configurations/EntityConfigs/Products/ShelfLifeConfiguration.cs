using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ShelfLifeConfiguration : IEntityTypeConfiguration<ShelfLife>
    {
        public void Configure(EntityTypeBuilder<ShelfLife> builder)
        {
            // Primary Key
            builder.HasKey(sl => sl.ShelfLifeId);

            // Property Configurations
            builder.Property(sl => sl.Value)
                   .IsRequired(); // Assuming Value is mandatory

            builder.Property(sl => sl.ShelfLifeType)
                   .IsRequired()  // Assuming ShelfLifeType is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements
        }
    }
}

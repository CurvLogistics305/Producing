using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class FreightClassConfiguration : IEntityTypeConfiguration<FreightClass>
    {
        public void Configure(EntityTypeBuilder<FreightClass> builder)
        {
            // Configure the primary key
            builder.HasKey(fc => fc.FreightClassId);

            // Configure the Key property
            builder.Property(fc => fc.Key)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(fc => fc.Value)
                .IsRequired(); // Ensure Value is required
        }
    }
}

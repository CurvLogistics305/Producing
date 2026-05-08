using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class MarginConfiguration : IEntityTypeConfiguration<Margin>
    {
        public void Configure(EntityTypeBuilder<Margin> builder)
        {
            // Primary Key
            builder.HasKey(m => m.MarginId);

            // Property Configurations
            builder.Property(m => m.TotalReceivableAmount)
                   .IsRequired()  // Assuming TotalReceivableAmount is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(m => m.TotalPayableAmount)
                   .IsRequired()  // Assuming TotalPayableAmount is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(m => m.Amount)
                   .IsRequired()  // Assuming Amount is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(m => m.Value)
                   .IsRequired()  // Assuming Value is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision
        }
    }
}

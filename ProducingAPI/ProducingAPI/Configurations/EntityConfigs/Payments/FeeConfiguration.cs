using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class FeeConfiguration : IEntityTypeConfiguration<Fee>
    {
        public void Configure(EntityTypeBuilder<Fee> builder)
        {
            // Primary Key
            builder.HasKey(f => f.FeeId);

            // Property Configurations
            builder.Property(f => f.Name)
                   .IsRequired()  // Assuming Name is mandatory
                   .HasMaxLength(200); // Adjust length based on your requirements

            builder.Property(f => f.Value)
                   .IsRequired()  // Assuming Value is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            // Fee→Payment relationship removed (Payment entity redesigned for OrderProduct-based history)
            // builder.HasOne(f => f.Payment)
            //        .WithMany(p => p.Fees)
            //        .HasForeignKey(f => f.PaymentId)
            //        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.PaymentId);

            builder.Property(p => p.Type)
                   .IsRequired();

            builder.Property(p => p.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.CheckNumber)
                   .HasMaxLength(100);

            builder.Property(p => p.PaidDate)
                   .IsRequired();

            builder.Property(p => p.Notes)
                   .HasMaxLength(500);

            builder.Property(p => p.CreatedAt)
                   .IsRequired();

            builder.HasOne(p => p.OrderProduct)
                   .WithMany(op => op.Payments)
                   .HasForeignKey(p => p.OrderProductId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.Order)
                   .WithMany(o => o.Payments)
                   .HasForeignKey(p => p.OrderId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.NoAction);

            // Indexes for payment history lookups and Type filtering
            builder.HasIndex(p => p.OrderProductId);
            builder.HasIndex(p => p.OrderId);
            builder.HasIndex(p => p.Type);
        }
    }
}

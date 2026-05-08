using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderAuditLogConfiguration : IEntityTypeConfiguration<OrderAuditLog>
    {
        public void Configure(EntityTypeBuilder<OrderAuditLog> builder)
        {
            builder.HasKey(x => x.OrderAuditLogId);

            builder.HasOne(x => x.Order)
                   .WithMany()
                   .HasForeignKey(x => x.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.EventType)
                   .HasConversion<int>();

            builder.Property(x => x.EntityLabel).HasMaxLength(256);
            builder.Property(x => x.FieldName).HasMaxLength(128);
            builder.Property(x => x.OldValue).HasMaxLength(1024);
            builder.Property(x => x.NewValue).HasMaxLength(1024);
            builder.Property(x => x.Description).HasMaxLength(2048);
        }
    }
}

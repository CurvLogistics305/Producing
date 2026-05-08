using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderStatusHistoryConfiguration : BaseEntityConfiguration<OrderStatusHistory>//IEntityTypeConfiguration<OrderStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
        {
            base.Configure(builder);

            // Primary Key
            builder.HasKey(osh => osh.OrderStatusHistoryId);

            // Foreign Key Configurations
            builder.HasOne(osh => osh.Order)
                   .WithMany()
                   .HasForeignKey(osh => osh.OrderId)
                   .OnDelete(DeleteBehavior.Cascade); // Ensures history is deleted if order is deleted

            builder.HasOne(osh => osh.OrderStatus)
                   .WithMany()
                   .HasForeignKey(osh => osh.OrderStatusId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevents accidental deletion of status records
        }
    }
}

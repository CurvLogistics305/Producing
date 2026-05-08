using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderCostConfiguration : IEntityTypeConfiguration<OrderCost>
    {
        public void Configure(EntityTypeBuilder<OrderCost> builder)
        {
            builder.HasKey(oc => new { oc.OrderId, oc.CostId });

            builder.HasOne(oc => oc.Order)
                .WithMany(o => o.OrderCosts)
                .HasForeignKey(oc => oc.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oc => oc.Cost)
                .WithMany(c => c.OrderCosts)
                .HasForeignKey(oc => oc.CostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

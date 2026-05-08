using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderRouteConfiguration : IEntityTypeConfiguration<OrderRoute>
    {
        public void Configure(EntityTypeBuilder<OrderRoute> builder)
        {
            builder.HasKey(or => new { or.OrderId, or.RouteId });

            builder.HasOne(or => or.Order)
                .WithMany(o => o.OrderRoutes)
                .HasForeignKey(or => or.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(or => or.Route)
                .WithMany(r => r.OrderRoutes)
                .HasForeignKey(or => or.RouteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
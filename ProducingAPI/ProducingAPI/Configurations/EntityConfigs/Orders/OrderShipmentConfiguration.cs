using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderShipmentConfiguration : IEntityTypeConfiguration<OrderShipment>
    {
        public void Configure(EntityTypeBuilder<OrderShipment> builder)
        {
            // Composite Key
            builder.HasKey(os => new { os.OrderId, os.ShipmentId });

            // Relationship to Order
            builder.HasOne(os => os.Order)
                .WithMany(o => o.OrderShipments)
                .HasForeignKey(os => os.OrderId)
                .OnDelete(DeleteBehavior.Cascade); // Ensure appropriate cascading behavior

            // Relationship to Shipment
            builder.HasOne(os => os.Shipment)
                .WithMany(s => s.OrderShipments)
                .HasForeignKey(os => os.ShipmentId)
                .OnDelete(DeleteBehavior.Restrict); // Ensure appropriate cascading behavior
        }
    }
}

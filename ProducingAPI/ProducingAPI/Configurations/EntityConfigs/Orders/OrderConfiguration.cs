using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderConfiguration : BaseEntityConfiguration<Order>//IEntityTypeConfiguration<Order>
    {
        public override void Configure(EntityTypeBuilder<Order> builder)
        {
            base.Configure(builder);

            // Primary Key
            //builder.HasKey(o => o.OrderId);

            builder.HasOne(o => o.OrderStatus)
                   .WithMany()
                   .HasForeignKey(o => o.OrderStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.CreatedBy)
                   .WithMany()
                   .HasForeignKey(o => o.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.UpdatedBy)
                   .WithMany()
                   .HasForeignKey(o => o.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            // Additional Customer participants
            builder.HasOne(o => o.BuyerCustomer)
                   .WithMany()
                   .HasForeignKey(o => o.BuyerCustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.GrowerCustomer)
                   .WithMany()
                   .HasForeignKey(o => o.GrowerCustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Carrier)
                   .WithMany()
                   .HasForeignKey(o => o.CarrierId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired(false);

            builder.HasOne(o => o.Transportation)
                   .WithOne(t => t.Order)
                   .HasForeignKey<Order>(o => o.TransportationId)
                   .OnDelete(DeleteBehavior.Restrict); //NOTE: Spi dihet a duhet me kon restrict qetu


            builder.HasOne(o => o.Origin)
                   .WithMany()
                   .HasForeignKey(o => o.OriginId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(o => o.Destination)
                   .WithMany()
                   .HasForeignKey(o => o.DestinationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.PickUp)
                   .WithMany()
                   .HasForeignKey(o => o.PickUpId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(o => o.Delivery)
                   .WithMany()
                   .HasForeignKey(o => o.DeliveryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // GlobalRoutes
            builder.HasOne(o => o.CustomerGlobalRoute)
                   .WithMany()
                   .HasForeignKey(o => o.CustomerGlobalRouteId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.CarrierGlobalRoute)
                   .WithMany()
                   .HasForeignKey(o => o.CarrierGlobalRouteId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Property Configurations
            builder.Property(o => o.InvoiceDate)
                   .IsRequired(false);

            builder.Property(o => o.PaymentDate)
                   .IsRequired(false);

            builder.Property(o => o.ReceivedCheckNumber)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(o => o.ReceivedDiscount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired(false);

            builder.Property(o => o.CopyToCarrierOrder)
                   .IsRequired(); // Assuming CopyToCarrierOrder is mandatory

            builder.Property(o => o.TotalMiles)
                   .IsRequired(); // Assuming TotalMiles is mandatory

            builder.HasMany(o => o.OrderProducts)
                    .WithOne(op => op.Order)
                    .HasForeignKey(op => op.OrderId);

            builder.HasMany(o => o.OrderCosts)
                    .WithOne(op => op.Order)
                    .HasForeignKey(op => op.OrderId); // Assuming Costs are deleted with the Order

            builder.HasMany(o => o.OrderRoutes)
                   .WithOne(or => or.Order)
                   .HasForeignKey(or => or.OrderId); // Assuming Route is deleted with the Order

            builder.HasMany(o => o.OrderDocuments)
                   .WithOne(od => od.Order)
                   .HasForeignKey(od => od.OrderId); // Assuming Route is deleted with the Order

            // Indexes for accounting queries (filter by status, group by customer)
            builder.HasIndex(o => o.OrderStatusId);
            builder.HasIndex(o => o.BuyerCustomerId);

            builder.HasMany(o => o.Invoices)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming Invoice is deleted with the Order

            builder.HasMany(o => o.Deductions)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming Deduction is deleted with the Order

            builder.HasMany(o => o.Equipments)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Restrict); // Assuming Equipments are deleted with the Order

            builder.HasMany(o => o.OrderShipments)
                    .WithOne(os => os.Order)
                    .HasForeignKey(os => os.OrderId);

            builder.HasMany(o => o.FlexAttributes)
                   .WithOne(fa => fa.Order)
                   .HasForeignKey(fa => fa.OrderId)
                   .OnDelete(DeleteBehavior.Cascade); // Assuming FlexAttributes are deleted with the Order

            builder.HasMany(o => o.LtlShipmentServiceWrappers)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming LtlShipmentServices are deleted with the Order

            builder.HasMany(o => o.Notes)
                   .WithOne(n => n.Order)
                   .HasForeignKey(n => n.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

//builder.HasOne(o => o.Customer)
//       .WithMany()
//       .HasForeignKey(o => o.CustomerId)
//       .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(o => o.ShipperVendorCustomer)
//       .WithMany()
//       .HasForeignKey(o => o.ShipperVendorCustomerId)
//       .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(o => o.VendorCustomer)
//       .WithMany()
//       .HasForeignKey(o => o.VendorCustomerId)
//       .OnDelete(DeleteBehavior.Restrict);
// Additional Customer participants

//builder.HasOne(o => o.ParentOrder)
//       .WithMany()
//       .HasForeignKey(o => o.ParentOrderId)
//       .OnDelete(DeleteBehavior.Restrict); // Or Restrict depending on your needs

// Foreign Key Configurations
//builder.HasOne(o => o.OrderType)
//       .WithMany()
//       .HasForeignKey(o => o.OrderTypeId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.HasOne(o => o.Vendor)
//       .WithMany()
//       .HasForeignKey(o => o.VendorId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.HasOne(o => o.Direction)
//       .WithMany()
//       .HasForeignKey(o => o.DirectionId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.HasOne(o => o.Shipment)
//       .WithMany()
//       .HasForeignKey(o => o.ShipmentId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.HasOne(o => o.Lane)
//       .WithMany(l => l.Orders)
//       .HasForeignKey(o => o.LaneId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.Property(o => o.StartDate)
//       .IsRequired(); // Assuming StartDate is mandatory

//builder.Property(o => o.EndDate)
//       .IsRequired(false); // Assuming EndDate is optional

// Collection Configurations
//builder.HasMany(o => o.Products)
//       .WithOne()
//       .OnDelete(DeleteBehavior.Cascade); // Assuming Products are deleted with the Order

//builder.HasMany(o => o.Drivers)
//       .WithOne()
//       .OnDelete(DeleteBehavior.Cascade); // Assuming Drivers are deleted with the Order

//builder.HasMany(o => o.Shipments)
//       .WithOne(s => s.Order)
//       .HasForeignKey(s => s.OrderId)
//       .OnDelete(DeleteBehavior.Cascade); // Assuming Shipments are deleted with the Order

//builder.HasMany(o => o.OriginFlexAttributes)
//       .WithOne()
//       .HasForeignKey(fa => fa.OriginOrderId)
//       .OnDelete(DeleteBehavior.Cascade); // Assuming OriginFlexAttributes are deleted with the Order

//builder.HasMany(o => o.DestinationFlexAttributes)
//       .WithOne()
//       .HasForeignKey(fa => fa.DestinationOrderId) // Explicit foreign key
//       .OnDelete(DeleteBehavior.Cascade); // Assuming DestinationFlexAttributes are deleted with the Order

//builder.HasMany(o => o.UserGroups)
//       .WithOne()
//       .OnDelete(DeleteBehavior.Cascade); // Assuming UserGroups are deleted with the Order

// Define the relationships with CustomerShipment and CarrierShipment
//builder.HasOne(o => o.CustomerShipment)
//       .WithMany(s => s.CustomerOrders)
//       .HasForeignKey(o => o.CustomerShipmentId)
//       .OnDelete(DeleteBehavior.Restrict); 

//builder.HasOne(o => o.CarrierShipment)
//       .WithMany(s => s.CarrierOrders)
//       .HasForeignKey(o => o.CarrierShipmentId)
//       .OnDelete(DeleteBehavior.Restrict); 
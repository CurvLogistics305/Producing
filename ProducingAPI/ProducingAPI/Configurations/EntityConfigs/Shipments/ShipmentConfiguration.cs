using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            // Primary Key
            builder.HasKey(s => s.ShipmentId);

            // Property Configurations
            builder.Property(s => s.CustomId)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(s => s.LtlShipment)
                   .IsRequired(); // Assuming LtlShipment is mandatory

            builder.Property(s => s.Phase)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(s => s.Details)
                   .IsRequired()
                   .HasMaxLength(1000); // Required with a maximum length

            builder.Property(s => s.Origin)
                   .IsRequired()
                   .HasMaxLength(200); // Required with a maximum length

            builder.Property(s => s.Destination)
                   .IsRequired()
                   .HasMaxLength(200); // Required with a maximum length

            // Foreign Key Configurations
            builder.HasOne(s => s.ShipmentStatus)
                   .WithMany()
                   .HasForeignKey(s => s.ShipmentStatusId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.StartDate)
                   .WithMany()
                   .HasForeignKey(s => s.ShipmentStartDateId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.EndDate)
                   .WithMany()
                   .HasForeignKey(s => s.ShipmentEndDateId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.Margin)
                   .WithMany()
                   .HasForeignKey(s => s.MarginId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.Transportation)
                   .WithMany()
                   .HasForeignKey(s => s.TransportationId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.Tracking)
                   .WithMany()
                   .HasForeignKey(s => s.TrackingId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(s => s.Lane)
                   .WithMany()
                   .HasForeignKey(s => s.LaneId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            // Collection Configurations
            builder.HasMany(s => s.GlobalRoutes)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming GlobalRoute entities are deleted with the Shipment

            builder.HasMany(s => s.ModeInfos)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming ModeInfo entities are deleted with the Shipment

            //builder.HasMany(s => s.Orders)
            //       .WithOne()
            //       .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(s => s.CustomerOrders)
            //       .WithOne()
            //       .OnDelete(DeleteBehavior.Cascade); // Assuming CustomerOrder entities are deleted with the Shipment

            //builder.HasMany(s => s.CarrierOrders)
            //       .WithOne()
            //       .OnDelete(DeleteBehavior.Cascade); // Assuming CarrierOrder entities are deleted with the Shipment

            builder.HasMany(s => s.Groups)
                   .WithOne()
                   .HasForeignKey("ShipmentId")
                   .OnDelete(DeleteBehavior.Restrict); // Assuming Groups are deleted with the Shipment

            builder.HasMany(s => s.Equipments)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Restrict); // Assuming Equipment entities are deleted with the Shipment

            builder.HasMany(s => s.Contributors)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming Contributors are deleted with the Shipment

            builder.HasMany(s => s.OrderShipments)
                    .WithOne(os => os.Shipment)
                    .HasForeignKey(os => os.ShipmentId);

            // Define the relationships for CustomerOrders and CarrierOrders
            //builder.HasMany(s => s.CustomerOrders)
            //       .WithOne(o => o.CustomerShipment)
            //       .HasForeignKey(o => o.CustomerShipmentId)
            //       .OnDelete(DeleteBehavior.Cascade); 

            //builder.HasMany(s => s.CarrierOrders)
            //       .WithOne(o => o.CarrierShipment)
            //       .HasForeignKey(o => o.CarrierShipmentId)
            //       .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}

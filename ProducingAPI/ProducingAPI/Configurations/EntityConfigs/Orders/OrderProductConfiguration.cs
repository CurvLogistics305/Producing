using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct> //BaseEntityConfiguration<OrderProduct>
    {
        //override 
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            //base.Configure(builder);

            builder.HasKey(op => op.Id);

            //builder.HasKey(op => new { op.OrderId, op.ProductId }); PREVIOUS FORM

            builder.HasOne(op => op.Order)
                .WithMany(o => o.OrderProducts)
                .HasForeignKey(op => op.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(op => op.Product)
                .WithMany(p => p.OrderProducts)
                .HasForeignKey(op => op.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(op => op.UOM)
                .HasMaxLength(20);

            builder.Property(op => op.OrderedQuantity)
                .HasColumnType("decimal(18,4)");

            builder.Property(op => op.QuantityUnit)
                .HasMaxLength(50);

            builder.Property(op => op.Temperature)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(op => op.TemperatureType)
                .HasMaxLength(40)
                .IsRequired(false);

            builder.Property(op => op.Price)
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            builder.Property(op => op.Cost)
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            builder.HasOne(o => o.ShipperVendorCustomer)
                   .WithMany()
                   .HasForeignKey(o => o.ShipperVendorCustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Indexes for accounting queries (group by vendor, join to Order)
            builder.HasIndex(op => op.ShipperVendorCustomerId);
            builder.HasIndex(op => op.OrderId);

            builder.Property(op => op.CheckNumber)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(op => op.Discount)
                .HasColumnType("decimal(18,2)")
                .IsRequired(false);
        }
    }
}

//builder.Property(op => op.HandlingQuantity)
//    .HasColumnType("decimal(18,4)");

//builder.Property(op => op.HandlingUnit)
//    .HasMaxLength(50);

//builder.Property(op => op.Rebate)
//    .HasColumnType("decimal(18,4)")
//    .IsRequired();

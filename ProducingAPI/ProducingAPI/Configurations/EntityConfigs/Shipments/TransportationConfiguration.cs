using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class TransportationConfiguration : BaseEntityConfiguration<Transportation>
    {
        public override void Configure(EntityTypeBuilder<Transportation> builder)
        {
            base.Configure(builder);

            builder.HasKey(t => t.TransportationId);

            builder.Property(t => t.TransportCode)
                   .HasMaxLength(50);

            builder.HasOne(t => t.Carrier)
                   .WithMany()
                   .HasForeignKey(t => t.CarrierId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired(false);

            // 1-to-1 with Order (Order already defines this)
            //builder.HasOne(t => t.Order)
            //       .WithOne(o => o.Transportation)
            //       .HasForeignKey<Transportation>(t => t.OrderId)
            //       .OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.FreightBilling)
                   .HasMaxLength(30); // "FOB", "Delivered"

            builder.Property(t => t.FreightCost)
                    .HasPrecision(18, 2);

            builder.Property(t => t.FreightPrice)
                   .HasPrecision(18, 2);

            builder.Property(t => t.Temperature)
                   .HasMaxLength(100);
        }
    }
}

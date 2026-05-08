using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderPhytoCertificateConfiguration : BaseEntityConfiguration<OrderPhytoCertificate>
    {
        public override void Configure(EntityTypeBuilder<OrderPhytoCertificate> builder)
        {
            base.Configure(builder);

            builder.HasKey(x => x.OrderPhytoCertificateId);

            builder.HasOne(x => x.Order)
                   .WithOne()
                   .HasForeignKey<OrderPhytoCertificate>(x => x.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.OrderId).IsUnique();
        }
    }
}

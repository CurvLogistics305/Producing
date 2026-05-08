using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderDocumentConfiguration : IEntityTypeConfiguration<OrderDocument>
    {
        public void Configure(EntityTypeBuilder<OrderDocument> builder)
        {
            builder.HasKey(od => new { od.OrderId, od.DocumentId });

            builder.HasOne(od => od.Order)
                .WithMany(o => o.OrderDocuments)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(od => od.Document)
                .WithMany(d => d.OrderDocuments)
                .HasForeignKey(od => od.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

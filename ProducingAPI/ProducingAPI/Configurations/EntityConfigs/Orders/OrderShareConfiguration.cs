using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;

namespace ProducingAPI.Configurations.EntityConfigs.Orders
{
    public class OrderShareConfiguration : IEntityTypeConfiguration<OrderShare>
    {
        public void Configure(EntityTypeBuilder<OrderShare> builder)
        {
            builder.HasKey(os => os.Id);

            builder.HasOne(os => os.Order)
                .WithMany(o => o.OrderShares)
                .HasForeignKey(os => os.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(os => os.User)
                .WithMany(u => u.OrderShares)
                .HasForeignKey(os => os.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // VERY IMPORTANT: prevent duplicates
            builder.HasIndex(os => new { os.OrderId, os.UserId })
                   .IsUnique();
        }
    }
}

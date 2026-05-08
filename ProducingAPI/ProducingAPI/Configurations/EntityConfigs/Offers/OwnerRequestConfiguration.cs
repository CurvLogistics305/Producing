using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;

namespace ProducingAPI.Configurations.EntityConfigs.Offers
{
    public class OwnerRequestConfiguration : IEntityTypeConfiguration<OwnerRequest>
    {
        public void Configure(EntityTypeBuilder<OwnerRequest> builder)
        {
            // Configure the primary key
            builder.HasKey(or => or.OwnerRequestId);

            // Configure the Amount property
            builder.Property(or => or.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Optionally set precision and scale for the decimal

            // Configure the LastUpdatedOn property
            builder.Property(or => or.LastUpdatedOn)
                .IsRequired();

            // Configure the one-to-many relationship with CostLineItems
            builder.HasMany(or => or.CostLineItems)
                .WithOne() // Assuming CostLineItem doesn't reference back to OwnerRequest
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete when OwnerRequest is deleted
        }
    }
}

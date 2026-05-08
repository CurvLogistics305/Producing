using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RateRangeConfiguration : IEntityTypeConfiguration<RateRange>
    {
        public void Configure(EntityTypeBuilder<RateRange> builder)
        {
            // Primary key
            builder.HasKey(rr => rr.RateRangeId);

            // Property configurations
            builder.Property(rr => rr.Min)
                   .IsRequired();

            builder.Property(rr => rr.Max)
                   .IsRequired();

            // Relationship with RateRangeType (One-to-Many)
            builder.HasMany(rr => rr.RateRangeTypes)
                   .WithOne()
                   .HasForeignKey("RateRangeId")  // Assuming RateRangeType will have a foreign key to RateRange
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

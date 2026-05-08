using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RateRangeTypeConfiguration : IEntityTypeConfiguration<RateRangeType>
    {
        public void Configure(EntityTypeBuilder<RateRangeType> builder)
        {
            // Primary key
            builder.HasKey(rt => rt.RateRangeTypeId);

            // Property configurations
            builder.Property(rt => rt.RateRangeValue)
                   .IsRequired();

            // Relationship with RateRange (Many-to-One)
            builder.HasOne(rt => rt.RateRange)
                   .WithMany(rr => rr.RateRangeTypes)
                   .HasForeignKey(rt => rt.RateRangeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

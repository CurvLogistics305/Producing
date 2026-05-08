using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class VolumeConfiguration : IEntityTypeConfiguration<Volume>
    {
        public void Configure(EntityTypeBuilder<Volume> builder)
        {
            // Configure the primary key
            builder.HasKey(v => v.VolumeId);

            // Configure the Value property
            builder.Property(v => v.Value)
                .IsRequired(); // Ensure Value is required

            // Configure the relationship with Unit
            builder.HasOne(v => v.Unit)
                .WithMany() // Assuming Unit has a one-to-many relationship with Volume
                .HasForeignKey(v => v.UnitId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;

namespace ProducingAPI.Configurations.EntityConfigs.Products.Metrics
{
    public class DimensionConfiguration : IEntityTypeConfiguration<Dimension>
    {
        public void Configure(EntityTypeBuilder<Dimension> builder)
        {
            // Configure the primary key
            builder.HasKey(d => d.DimensionId);

            // Configure the Length property
            builder.Property(d => d.Length)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Optionally set precision and scale for Length

            // Configure the Width property
            builder.Property(d => d.Width)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Optionally set precision and scale for Width

            // Configure the Height property
            builder.Property(d => d.Height)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Optionally set precision and scale for Height

            // Configure the Unit property
            builder.Property(d => d.Unit)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Unit
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class ScacConfiguration : IEntityTypeConfiguration<Scac>
    {
        public void Configure(EntityTypeBuilder<Scac> builder)
        {
            // Primary Key
            builder.HasKey(s => s.ScacId);

            // Property Configurations
            builder.Property(s => s.ScacCode)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(s => s.Deleted)
                   .IsRequired();

            builder.Property(s => s.Active)
                   .IsRequired();

            builder.Property(s => s.CreatedOn)
                   .IsRequired();

            builder.Property(s => s.LastUpdatedOn)
                   .IsRequired();
        }
    }
}

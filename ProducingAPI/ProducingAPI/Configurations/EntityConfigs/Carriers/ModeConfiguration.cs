using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class ModeConfiguration : IEntityTypeConfiguration<Mode>
    {
        public void Configure(EntityTypeBuilder<Mode> builder)
        {
            // Primary Key
            builder.HasKey(m => m.ModeId);

            // Property Configurations

            // Configuring ModeCode property
            builder.Property(m => m.ModeCode)
                   .IsRequired()
                   .HasMaxLength(50); // Adjust length based on your needs

            // Configuring Deleted property
            builder.Property(m => m.Deleted)
                   .IsRequired();
        }
    }
}

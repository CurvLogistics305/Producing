using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;

namespace ProducingAPI.Configurations.EntityConfigs.Assets
{
    public class MovementStatusConfiguration : IEntityTypeConfiguration<MovementStatus>
    {
        public void Configure(EntityTypeBuilder<MovementStatus> builder)
        {
            // Primary Key
            builder.HasKey(ms => ms.MovementStatusId);

            // Property Configurations
            builder.Property(ms => ms.StatusUpdatedOn)
                   .IsRequired();

            builder.Property(ms => ms.UpdatedOn)
                   .IsRequired();

            builder.Property(ms => ms.Value)
                   .IsRequired()
                   .HasMaxLength(100); // Adjust length based on your requirements
        }
    }
}

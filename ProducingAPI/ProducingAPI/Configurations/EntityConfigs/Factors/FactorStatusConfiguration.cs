using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;

namespace ProducingAPI.Configurations.EntityConfigs.Factors
{
    public class FactorStatusConfiguration : IEntityTypeConfiguration<FactorStatus>
    {
        public void Configure(EntityTypeBuilder<FactorStatus> builder)
        {
            // Primary Key
            builder.HasKey(cs => cs.FactorStatusId);

            // Property Configurations
            builder.Property(cs => cs.Notes)
                   .HasMaxLength(500);

            builder.Property(cs => cs.Description)
                   .HasMaxLength(1000);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsuranceEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances.Insurance;

namespace ProducingAPI.Configurations.EntityConfigs.Insurance
{
    public class InsuranceConfiguration : IEntityTypeConfiguration<InsuranceEntity>
    {
        public void Configure(EntityTypeBuilder<InsuranceEntity> builder)
        {
            // Primary Key
            builder.HasKey(i => i.InsuranceId);

            // Property Configurations
            builder.Property(i => i.InsuranceType)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(i => i.Amount)
                   .IsRequired();

            builder.Property(i => i.ExpirationDate)
                   .IsRequired();

            builder.Property(i => i.Provider)
                   .HasMaxLength(100);

            builder.Property(i => i.Producer)
                   .HasMaxLength(100);

            builder.Property(i => i.Notes)
                   .HasMaxLength(500);

            builder.Property(i => i.PolicyNo)
                   .IsRequired();

            builder.Property(i => i.State)
                   .HasMaxLength(50);

            builder.Property(i => i.RefCoverage)
                   .IsRequired();

            builder.Property(i => i.Deleted)
                   .IsRequired();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class AuthorityConfiguration : IEntityTypeConfiguration<Authority>
    {
        public void Configure(EntityTypeBuilder<Authority> builder)
        {
            // Primary Key
            builder.HasKey(a => a.AuthorityId);

            // Property Configurations
            builder.Property(a => a.CommonAuthority)
                   .IsRequired(false)
                   .HasMaxLength(100);

            builder.Property(a => a.ContractAuthority)
                   .IsRequired(false)
                   .HasMaxLength(100);
        }
    }
}

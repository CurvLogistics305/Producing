using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;

namespace ProducingAPI.Configurations.EntityConfigs.Insurance
{
    public class BusinessClaimConfiguration : IEntityTypeConfiguration<BusinessClaim>
    {
        public void Configure(EntityTypeBuilder<BusinessClaim> builder)
        {
            // Primary Key
            builder.HasKey(bc => bc.ClaimId);

            // Property Configurations
            builder.Property(bc => bc.ClaimName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(bc => bc.Description)
                   .HasMaxLength(500);

            builder.Property(bc => bc.FaxNumber)
                   .HasMaxLength(50);

            // Relationship Configuration
            builder.HasOne(bc => bc.BillingContact)
                   .WithMany()
                   .HasForeignKey(bc => bc.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;

namespace ProducingAPI.Configurations.EntityConfigs.ContactInfo
{
    public class ContactOwnerConfiguration : IEntityTypeConfiguration<ContactOwner>
    {
        public void Configure(EntityTypeBuilder<ContactOwner> builder)
        {
            // Primary Key
            builder.HasKey(co => co.ContactOwnerId);

            // Property Configurations
            builder.Property(co => co.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // Relationships
            builder.HasOne(co => co.ContactInfo)
                   .WithMany()
                   .HasForeignKey(co => co.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

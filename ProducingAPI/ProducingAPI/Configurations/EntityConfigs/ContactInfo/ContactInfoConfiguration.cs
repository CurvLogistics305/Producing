using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Configurations.EntityConfigs.ContactInfo
{
    public class ContactInfoConfiguration : BaseEntityConfiguration<ContactInfoEntity>//IEntityTypeConfiguration<ContactInfoEntity>
    {
        public override void Configure(EntityTypeBuilder<ContactInfoEntity> builder)
        {
            base.Configure(builder);

            // Primary Key
            builder.HasKey(ci => ci.ContactInfoId);

            // Property Configurations
            builder.Property(ci => ci.Name)
                   .IsRequired()
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(ci => ci.Title)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(ci => ci.NickName)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(ci => ci.DateOfBirth)
                   .HasColumnType("date") // Maps to SQL `date` type
                   .IsRequired(false);

            // Configuring Collection Relationships
            builder.HasMany(ci => ci.Addresses)
                   .WithOne()
                   .HasForeignKey("ContactInfoId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(ci => ci.Emails)
                   .WithOne()
                   .HasForeignKey("ContactInfoId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(ci => ci.Phones)
                   .WithOne()
                   .HasForeignKey("ContactInfoId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;

namespace ProducingAPI.Configurations.EntityConfigs.Accounts
{
    public class AccountDetailConfiguration : IEntityTypeConfiguration<AccountDetail>
    {
        public void Configure(EntityTypeBuilder<AccountDetail> builder)
        {
            // Configure the primary key
            builder.HasKey(ad => ad.AccountDetailId);

            // Configure properties
            builder.Property(ad => ad.Type)
                .IsRequired()
                .HasMaxLength(50); // Optionally define max length for Type

            builder.Property(ad => ad.Name)
                .IsRequired()
                .HasMaxLength(100); // Optionally define max length for Name

            builder.Property(ad => ad.McNumber)
                .HasMaxLength(20); // Optionally define max length for McNumber

            builder.Property(ad => ad.DotNumber)
                .HasMaxLength(20); // Optionally define max length for DotNumber

            builder.Property(ad => ad.IsShareable)
                .IsRequired(); // Boolean value, is required by default

            // Configure relationships
            builder.HasMany(ad => ad.OfferContacts)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade); // Specify behavior on delete (e.g., Cascade)

            builder.HasMany(ad => ad.Emails)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade); // Configure email relationship
        }
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;

namespace ProducingAPI.Configurations.EntityConfigs.Accounts
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            // Configure the primary key
            builder.HasKey(a => a.AccountId);

            // Set required fields
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100); // Optionally, define a max length

            builder.Property(a => a.Type)
                .IsRequired()
                .HasMaxLength(50); // Optionally, define a max length

            builder.HasOne(a => a.AccountDetail)
                   .WithMany()
                   .HasForeignKey(a => a.AccountDetailId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;

namespace ProducingAPI.Configurations.EntityConfigs.Customers.CustomerCreditApplication
{
    public class CustomerCreditStatusConfiguration : IEntityTypeConfiguration<CustomerCreditStatus>
    {
        public void Configure(EntityTypeBuilder<CustomerCreditStatus> builder)
        {
            //builder.ToTable("CustomerCreditStatus");

            builder.HasKey(x => x.CustomerCreditStatusId);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Description)
                   .HasMaxLength(500);
        }
    }
}

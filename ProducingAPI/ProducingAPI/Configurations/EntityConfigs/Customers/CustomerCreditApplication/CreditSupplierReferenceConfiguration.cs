using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;

namespace ProducingAPI.Configurations.EntityConfigs.Customers.CustomerCreditApplication
{
    public class CreditSupplierReferenceConfiguration
        : IEntityTypeConfiguration<CreditSupplierReference>
    {
        public void Configure(EntityTypeBuilder<CreditSupplierReference> builder)
        {
            builder.HasKey(sr => sr.CreditSupplierReferenceId);

            builder.Property(sr => sr.SupplierName)
                .IsRequired();

            builder.HasOne(sr => sr.CustomerCreditApplication)
                .WithMany(ca => ca.SupplierReferences)
                .HasForeignKey(sr => sr.CustomerCreditApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

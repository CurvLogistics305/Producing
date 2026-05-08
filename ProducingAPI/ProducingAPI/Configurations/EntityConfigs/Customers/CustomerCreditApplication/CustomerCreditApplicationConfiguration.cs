using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using CustomerCreditApplicationEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit.CustomerCreditApplication;

namespace ProducingAPI.Configurations.EntityConfigs.Customers.CustomerCreditApplication
{
    public class CustomerCreditApplicationConfiguration
        : BaseEntityConfiguration<CustomerCreditApplicationEntity>
    {
        public override void Configure(EntityTypeBuilder<CustomerCreditApplicationEntity> builder)
        {
            base.Configure(builder);

            // Customer
            builder.HasOne(ca => ca.Customer)
                .WithMany()
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Document
            builder.HasOne(ca => ca.Document)
                .WithMany() // Document does NOT expose a list of CreditApplications
                .HasForeignKey(ca => ca.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supplier References
            builder.HasMany(ca => ca.SupplierReferences)
                .WithOne(sr => sr.CustomerCreditApplication)
                .HasForeignKey(sr => sr.CustomerCreditApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

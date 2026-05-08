using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            // Primary Key
            builder.HasKey(i => i.InvoiceId);

            // Property Configurations
            builder.Property(i => i.Status)
                   .HasMaxLength(100); // Assuming Status is optional with a maximum length

            builder.Property(i => i.InvoiceNumber)
                   .IsRequired()  // Assuming InvoiceNumber is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(i => i.Amount)
                   .IsRequired()  // Assuming Amount is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(i => i.DeductionAmount)
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision for optional field

            builder.Property(i => i.SalesCostWeight)
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision for optional field

            builder.Property(i => i.GrossNetPallet)
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision for optional field

            builder.Property(i => i.MarginProfitCartons)
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision for optional field

            builder.Property(i => i.InvoiceDate)
                   .IsRequired(); // Assuming InvoiceDate is mandatory

            builder.Property(i => i.DueDate)
                   .IsRequired(); // Assuming DueDate is mandatory

            builder.Property(i => i.IsFullyPaid)
                   .IsRequired(); // Assuming IsFullyPaid is mandatory

            // Foreign Key Configurations
            builder.HasOne(i => i.Order)
                   .WithMany(o => o.Invoices)
                   .HasForeignKey(i => i.OrderId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(i => i.Document)
                   .WithMany()
                   .HasForeignKey(i => i.DocumentId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

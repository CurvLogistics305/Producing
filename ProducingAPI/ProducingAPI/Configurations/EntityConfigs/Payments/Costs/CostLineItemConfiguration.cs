using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;

namespace ProducingAPI.Configurations.EntityConfigs.Payments.Costs
{
    public class CostLineItemConfiguration : IEntityTypeConfiguration<CostLineItem>
    {
        public void Configure(EntityTypeBuilder<CostLineItem> builder)
        {
            // Primary Key
            builder.HasKey(cli => cli.CostLineItemId);

            // Property Configurations
            builder.Property(cli => cli.Type)
                   .IsRequired()  // Assuming Type is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(cli => cli.Code)
                   .HasMaxLength(50); // Assuming Code is optional with a maximum length

            builder.Property(cli => cli.Amount)
                   .IsRequired()  // Assuming Amount is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(cli => cli.Qty)
                   .IsRequired(); // Assuming Qty is mandatory

            builder.Property(cli => cli.Price)
                   .IsRequired()  // Assuming Price is mandatory
                   .HasColumnType("decimal(18,2)"); // Configuring decimal precision

            builder.Property(cli => cli.Billable)
                   .IsRequired(); // Assuming Billable is mandatory

            builder.Property(cli => cli.Notes)
                   .HasMaxLength(500); // Assuming Notes is optional with a maximum length

            // Foreign Key Configuration
            builder.HasOne(cli => cli.Cost)
                   .WithMany(c => c.CostLineItems)
                   .HasForeignKey(cli => cli.CostId)
                   .OnDelete(DeleteBehavior.Cascade); // Assuming cascade delete behavior
        }
    }
}

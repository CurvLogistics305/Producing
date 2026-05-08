using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;

namespace ProducingAPI.Configurations.EntityConfigs.Payments.Costs
{
    public class CostConfiguration : IEntityTypeConfiguration<Cost>
    {
        public void Configure(EntityTypeBuilder<Cost> builder)
        {
            // Primary Key
            builder.HasKey(c => c.CostId);

            // Property Configurations
            builder.Property(c => c.Type)
                   .IsRequired()  // Assuming Type is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(c => c.Notes)
                   .HasMaxLength(500); // Assuming Notes is optional with a maximum length

            builder.Property(c => c.SubTotal)
                    .IsRequired()
                    .HasColumnType("decimal(18,4)");

            //builder.Property(c => c.TotalTax)
            //        .IsRequired()
            //        .HasColumnType("decimal(18,4)");

            builder.Property(c => c.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,4)");

            builder.Property(c => c.TotalAmount)
                    .IsRequired()
                    .HasColumnType("decimal(18,4)");

            builder.Property(c => c.Billable)
                   .IsRequired(); // Assuming Billable is mandatory

            builder.Property(c => c.Description)
                   .IsRequired()  // Assuming Description is mandatory
                   .HasMaxLength(200); // Adjust length based on your requirements

            // Collection Configurations
            builder.HasMany(c => c.CostLineItems)
                   .WithOne(cli => cli.Cost)
                   .HasForeignKey(cli => cli.CostId)
                   .OnDelete(DeleteBehavior.Cascade); // Assuming cascade delete behavior for LineItems
        }
    }
}

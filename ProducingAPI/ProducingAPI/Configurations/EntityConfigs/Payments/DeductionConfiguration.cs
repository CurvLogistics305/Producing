using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class DeductionConfiguration : IEntityTypeConfiguration<Deduction>
    {
        public void Configure(EntityTypeBuilder<Deduction> builder)
        {
            // Primary Key
            builder.HasKey(d => d.DeductionId);

            // Property Configurations
            builder.Property(d => d.Description)
                   .HasMaxLength(500); // Assuming Description is optional with a maximum length

            builder.Property(d => d.Amount)
                   .IsRequired(); // Assuming Amount is mandatory

            builder.Property(d => d.Date)
                   .IsRequired(); // Assuming Date is mandatory

            builder.Property(d => d.IssueDate)
                   .IsRequired(); // Assuming IssueDate is mandatory
        }
    }
}

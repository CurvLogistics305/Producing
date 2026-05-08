using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class OriginConfiguration : IEntityTypeConfiguration<Origin>
    {
        public void Configure(EntityTypeBuilder<Origin> builder)
        {
            // Configure the primary key
            builder.HasKey(o => o.OriginId);

            // Configure the Name property
            builder.Property(o => o.Name)
                .IsRequired(false)  // Name is optional
                .HasMaxLength(100);  // Optionally set a max length for Name

            // Configure the Timezone property
            builder.Property(o => o.TimeZone)
                .IsRequired(false)  // Timezone is optional
                .HasMaxLength(50);   // Optionally set a max length for Timezone

            // Configure the relationship with Address
            builder.HasOne(o => o.Address)
                .WithMany()  // Assuming Address has a one-to-many relationship with Origin
                .HasForeignKey(o => o.AddressId)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete behavior
        }
    }
}

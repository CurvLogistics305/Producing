using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;

namespace ProducingAPI.Configurations.EntityConfigs.Assets.Equipments
{
    public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> builder)
        {
            // Primary Key
            builder.HasKey(e => e.EquipmentId);

            // Property Configurations
            builder.Property(e => e.EquipmentType)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(e => e.Qty)
                   .IsRequired();

            builder.Property(e => e.Size)
                   .HasMaxLength(50);

            // Relationship with EquipmentAttributes (One-to-One)
            builder.HasOne(e => e.EquipmentAttributes)
                   .WithOne()
                   .HasForeignKey<Equipment>(e => e.EquipmentAttributeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

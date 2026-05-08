using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;

namespace ProducingAPI.Configurations.EntityConfigs.Assets.Equipments
{
    public class EquipmentAttributeConfiguration : IEntityTypeConfiguration<EquipmentAttribute>
    {
        public void Configure(EntityTypeBuilder<EquipmentAttribute> builder)
        {
            // Primary key
            builder.HasKey(ea => ea.EquipmentAttributeId);

            // Properties
            builder.Property(ea => ea.Description)
                   .HasMaxLength(500);

            builder.Property(ea => ea.Active)
                   .IsRequired();

            builder.HasOne(ea => ea.Weight)
                   .WithMany(w => w.EquipmentAttributes)
                   .HasForeignKey(ea => ea.WeightId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ea => ea.Temperature)
                   .WithMany(t => t.EquipmentAttributes)
                   .HasForeignKey(ea => ea.TemperatureId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;

namespace ProducingAPI.Configurations.EntityConfigs.Assets
{
    public class TrackingConfiguration : IEntityTypeConfiguration<Tracking>
    {
        public void Configure(EntityTypeBuilder<Tracking> builder)
        {
            // Primary Key
            builder.HasKey(t => t.TrackingId);

            builder.Property(t => t.Description)
                    .HasMaxLength(500); // Assuming Description is optional with a maximum length

            builder.Property(t => t.Source)
                   .HasMaxLength(100); // Assuming Source is optional with a maximum length

            // Configuring Address Relationship
            builder.HasOne(t => t.Address)
                   .WithMany() // Assuming Address can be shared; adjust as necessary
                   .HasForeignKey(t => t.AddressId)
                   .OnDelete(DeleteBehavior.Restrict); // Use Restrict to prevent cascading delete

            builder.HasOne(t => t.RouteStep)
                    .WithMany()
                    .HasForeignKey(t => t.RouteStepId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.LastEtaDetail)
                   .WithMany()
                   .HasForeignKey(t => t.LastEtaDetailId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

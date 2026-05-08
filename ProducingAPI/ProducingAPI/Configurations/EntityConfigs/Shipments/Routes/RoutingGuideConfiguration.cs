using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RoutingGuideConfiguration : IEntityTypeConfiguration<RoutingGuide>
    {
        public void Configure(EntityTypeBuilder<RoutingGuide> builder)
        {
            // Primary key
            builder.HasKey(rg => rg.RoutingGuideId);

            // Property configurations
            builder.Property(rg => rg.CustomId)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming a reasonable max length for customId

            builder.Property(rg => rg.StartDate)
                   .IsRequired();

            builder.Property(rg => rg.EndDate)
                   .IsRequired();

            builder.Property(rg => rg.ContractCount)
                   .IsRequired();

            builder.Property(rg => rg.Name)
                   .IsRequired()
                   .HasMaxLength(200);  // Assuming a reasonable max length for the name

            builder.Property(rg => rg.Mode)
                   .IsRequired()
                   .HasMaxLength(50);  // Assuming a reasonable max length for the mode

            builder.Property(rg => rg.ServiceType)
                   .IsRequired()
                   .HasMaxLength(50);  // Assuming a reasonable max length for the service type

            builder.Property(rg => rg.Size)
                   .IsRequired()
                   .HasMaxLength(50);  // Assuming a reasonable max length for the size

            builder.Property(rg => rg.IsHazmat)
                   .IsRequired();

            builder.Property(rg => rg.LowCostPrecedence)
                   .IsRequired();

            // Relationship with CreatedBy (User)
            builder.HasOne(rg => rg.CreatedBy)
                   .WithMany()
                   .HasForeignKey(rg => rg.AuthorId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deleting User if referenced by RoutingGuide

            // Relationship with Customer
            builder.HasOne(rg => rg.Customer)
                   .WithMany()
                   .HasForeignKey(rg => rg.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Origin (Location)
            builder.HasOne(rg => rg.Origin)
                   .WithMany()
                   .HasForeignKey(rg => rg.OriginId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Destination (Location)
            builder.HasOne(rg => rg.Destination)
                   .WithMany()
                   .HasForeignKey(rg => rg.DestinationId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Equipment
            builder.HasOne(rg => rg.Equipment)
                   .WithMany()
                   .HasForeignKey(rg => rg.EquipmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with RoutingStatus
            builder.HasOne(rg => rg.RoutingStatus)
                   .WithMany()
                   .HasForeignKey(rg => rg.RoutingStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with RateRange
            builder.HasOne(rg => rg.RateRange)
                   .WithMany()
                   .HasForeignKey(rg => rg.RateRangeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with UserGroups (One-to-Many)
            builder.HasMany(rg => rg.UserGroups)
                   .WithOne()
                   .HasForeignKey("RoutingGuideId")
                   .OnDelete(DeleteBehavior.Cascade);  // Deleting RoutingGuide deletes associated UserGroups

            // Relationship with RoutingSequences (One-to-Many)
            builder.HasMany(rg => rg.RoutingSequences)
                   .WithOne()
                   .HasForeignKey("RoutingGuideId")
                   .OnDelete(DeleteBehavior.Cascade);  // Deleting RoutingGuide deletes associated RoutingSequences
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;

namespace ProducingAPI.Configurations.EntityConfigs.Offers
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            // Configure the primary key
            builder.HasKey(o => o.OfferId);

            // Configure the OfferId property as a string
            builder.Property(o => o.OfferId)
                .IsRequired()
                .HasMaxLength(50); // Optionally set max length for OfferId

            // Configure other basic properties
            builder.Property(o => o.CustomId)
                .HasMaxLength(100);

            builder.Property(o => o.OfferType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(o => o.CreatedOn)
                .IsRequired();

            builder.Property(o => o.LastUpdatedOn)
                .IsRequired();

            builder.Property(o => o.RespondedDate)
                .IsRequired();

            builder.Property(o => o.NumberOfVisits)
                .IsRequired();

            builder.Property(o => o.Uncounterable)
                .IsRequired();

            builder.Property(o => o.Hod)
                .IsRequired();

            builder.Property(o => o.ExpiryDate)
                .IsRequired();

            builder.Property(o => o.RequestSourceType)
                .HasMaxLength(50);

            builder.Property(o => o.SourceRoutingGuideId)
                .HasMaxLength(50);

            builder.Property(o => o.RoutingGuideCustomId)
                .HasMaxLength(50);

            builder.Property(o => o.RoutingGuideName)
                .HasMaxLength(100);

            // Configure foreign key relationships
            builder.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.AccountDetail)
                .WithMany()
                .HasForeignKey(o => o.AccountDetailId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Origin)
                .WithMany()
                .HasForeignKey(o => o.OriginId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(o => o.Destination)
                .WithMany()
                .HasForeignKey(o => o.DestinationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(o => o.PickUpDate)
                .WithMany()
                .HasForeignKey(o => o.PickUpDateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.DeliveryDate)
                .WithMany()
                .HasForeignKey(o => o.DeliveryDateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Transportation)
                .WithMany()
                .HasForeignKey(o => o.TransportationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Currency)
                .WithMany()
                .HasForeignKey(o => o.CurrencyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Withdrawal)
                .WithMany()
                .HasForeignKey(o => o.WithdrawalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Rejection)
                .WithMany()
                .HasForeignKey(o => o.RejectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Comment)
                .WithMany()
                .HasForeignKey(o => o.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure many-to-many or one-to-many relationships
            builder.HasMany(o => o.Tags)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Quotes)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Equipments)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.OfferServices)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.ShipLocations)
                .WithOne()
                .OnDelete(DeleteBehavior.Restrict); // ✅ Prevents cascade delete issues

            builder.HasMany(o => o.CustomerOrders)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

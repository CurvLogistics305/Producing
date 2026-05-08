using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductConfiguration : BaseEntityConfiguration<Product>//IEntityTypeConfiguration<Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);

            // Set primary key
            builder.HasKey(p => p.ProductId);

            // Set required fields
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(p => p.CategoryId)
                .IsRequired(false);

            builder.HasOne(p => p.Country)
               .WithMany()
               .HasForeignKey(p => p.CountryId);

            // Set relationships and foreign keys
            builder.HasOne(p => p.ProductStatus)
                .WithMany()
                .HasForeignKey(p => p.ProductStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Collection navigation properties
            builder.HasMany(p => p.ProductAttributes)
                .WithOne()
                .HasForeignKey(pa => pa.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product to Note Many-to-Many relationship
            builder.HasMany(p => p.ProductNotes)
                .WithOne(pn => pn.Product)
                .HasForeignKey(pn => pn.ProductId);

            // Product to Package Many-to-Many relationship
            builder.HasMany(p => p.ProductPackages)
                .WithOne(pp => pp.Product)
                .HasForeignKey(pp => pp.ProductId);

            // Product to PickUpLocation Many-to-Many relationship
            builder.HasMany(p => p.ProductPickUpLocations)
                .WithOne(ppl => ppl.Product)
                .HasForeignKey(ppl => ppl.ProductId);

            // Product to DeliveryLocation Many-to-Many relationship
            builder.HasMany(p => p.ProductDeliveryLocations)
                .WithOne(pdl => pdl.Product)
                .HasForeignKey(pdl => pdl.ProductId);

            // Product to ProductDetails Many-to-Many relationship
            builder.HasMany(p => p.ProductDetails)
                .WithOne(pd => pd.Product)
                .HasForeignKey(pd => pd.ProductId);

            // Optional fields
            builder.Property(p => p.CustomId)
                .HasMaxLength(50);

            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            builder.Property(p => p.Note)
                .HasMaxLength(500);

            builder.Property(p => p.CatchWeightType)
                .HasMaxLength(50);

            builder.HasOne(p => p.Weight)
                .WithMany()
                .HasForeignKey(p => p.WeightId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
//builder.Property(p => p.Price)
//    .IsRequired()
//    .HasColumnType("decimal(18,2)");

//builder.Property(p => p.QuantityId)
//    .IsRequired();

//builder.Property(p => p.QtyUnitId)
//    .IsRequired();

//builder.Property(p => p.HandlingQuantityId)
//    .IsRequired();

//builder.Property(p => p.HandlingQtyUnitId)
//    .IsRequired();

//builder.Property(p => p.Currency)
//    .HasPrecision(18, 2);

//builder.Property(p => p.TotalValue)
//    .HasPrecision(18, 2);

//builder.HasOne(p => p.Quantity)
//    .WithMany()
//    .HasForeignKey(p => p.QuantityId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.QtyUnit)
//    .WithMany()
//    .HasForeignKey(p => p.QtyUnitId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.HandlingQuantity)
//    .WithMany()
//    .HasForeignKey(p => p.HandlingQuantityId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.HandlingQtyUnit)
//    .WithMany()
//    .HasForeignKey(p => p.HandlingQtyUnitId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Value)
//    .WithMany()
//    .HasForeignKey(p => p.ValueId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.TemperatureInstructions)
//    .WithMany()
//    .HasForeignKey(p => p.TemperatureId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.FreightClass)
//    .WithMany()
//    .HasForeignKey(p => p.FreightClassId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Volume)
//    .WithMany()
//    .HasForeignKey(p => p.VolumeId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Dimensions)
//    .WithMany()
//    .HasForeignKey(p => p.DimensionsId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Weight)
//    .WithMany()
//    .HasForeignKey(p => p.WeightId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Customer)
//    .WithMany()
//    .HasForeignKey(p => p.CustomerId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.ContactInfo)
//    .WithMany()
//    .HasForeignKey(p => p.ContactInfoId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Location)
//    .WithMany()
//    .HasForeignKey(p => p.LocationId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.ShelfLife)
//    .WithMany()
//    .HasForeignKey(p => p.ShelfLifeId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.Traceability)
//    .WithMany()
//    .HasForeignKey(p => p.TraceabilityId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasOne(p => p.SpecialCondition)
//    .WithMany()
//    .HasForeignKey(p => p.SpecialConditionId)
//    .OnDelete(DeleteBehavior.Restrict);

//builder.HasMany(p => p.ProductDocuments)
//    .WithOne(pd => pd.Product)
//    .HasForeignKey(pd => pd.ProductId);

//builder.Property(p => p.Country)
//    .HasMaxLength(100);

//builder.Property(p => p.Identification)
//    .HasMaxLength(100);

//builder.Property(p => p.LotNumber)
//    .HasMaxLength(100);

//builder.Property(p => p.ShippingName)
//    .HasMaxLength(255);

//builder.Property(p => p.Nmfc)
//    .HasMaxLength(100);

//builder.Property(p => p.Ref)
//    .HasMaxLength(100);

//builder.Property(p => p.PackingGroup)
//    .HasMaxLength(50);

//builder.Property(p => p.Unit)
//    .HasMaxLength(50);

//builder.Property(p => p.HandlingUnit)
//    .HasMaxLength(50);

//builder.HasOne(p => p.Document)
//    .WithMany()
//    .HasForeignKey(p => p.DocumentId)
//    .OnDelete(DeleteBehavior.Cascade);
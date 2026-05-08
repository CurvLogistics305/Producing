using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductDocumentConfiguration : IEntityTypeConfiguration<ProductDocument>
    {
        public void Configure(EntityTypeBuilder<ProductDocument> builder)
        {
            builder.HasKey(pd => new { pd.ProductId, pd.DocumentId });

            //builder.HasOne(pd => pd.Product)
            //    .WithMany(p => p.ProductDocuments)
            //    .HasForeignKey(pd => pd.ProductId)
            //    .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pd => pd.Document)
                .WithMany(d => d.ProductDocuments)
                .HasForeignKey(pd => pd.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

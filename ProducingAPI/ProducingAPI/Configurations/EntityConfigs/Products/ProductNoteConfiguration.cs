using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductNoteConfiguration : IEntityTypeConfiguration<ProductNote>
    {
        public void Configure(EntityTypeBuilder<ProductNote> builder)
        {
            // Defining composite primary key
            builder.HasKey(pn => new { pn.ProductId, pn.NoteId });

            // Foreign key relationship with Product
            builder.HasOne(pn => pn.Product)
                .WithMany(p => p.ProductNotes) // Assuming Product has a collection of ProductNotes
                .HasForeignKey(pn => pn.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Product is deleted

            // Foreign key relationship with Note
            builder.HasOne(pn => pn.Note)
                .WithMany() // Assuming Note does not have a collection of ProductNotes
                .HasForeignKey(pn => pn.NoteId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Note is deleted
        }
    }
}

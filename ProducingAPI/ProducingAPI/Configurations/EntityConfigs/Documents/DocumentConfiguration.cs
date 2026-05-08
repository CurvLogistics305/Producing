using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;

namespace ProducingAPI.Configurations.EntityConfigs.Documents
{
    public class DocumentConfiguration : BaseEntityConfiguration<Document>// : IEntityTypeConfiguration<Document>
    {
        public override void Configure(EntityTypeBuilder<Document> builder)
        {
            base.Configure(builder);

            builder.HasKey(d => d.DocumentId);

            builder.HasOne(d => d.DocType)
                   .WithMany()
                   .HasForeignKey(d => d.DocTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(d => d.User)
            //       .WithMany(u => u.Documents)
            //       .HasForeignKey(d => d.UserId)
            //       .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(d => d.Files)
                   .WithOne(f => f.Document)
                   .HasForeignKey(f => f.DocumentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

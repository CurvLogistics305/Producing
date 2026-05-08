using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;

namespace ProducingAPI.Configurations.EntityConfigs
{
    public class NoteConfiguration : BaseEntityConfiguration<Note>
    {
        public override void Configure(EntityTypeBuilder<Note> builder)
        {
            base.Configure(builder);

            builder.HasKey(n => n.NoteId);

            builder.Property(n => n.Content)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne(n => n.Order)
                .WithMany(o => o.Notes)
                .HasForeignKey(n => n.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

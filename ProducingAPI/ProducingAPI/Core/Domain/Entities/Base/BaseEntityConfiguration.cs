using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProducingAPI.Core.Domain.Entities.Base
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasOne(e => e.CreatedBy)
                   .WithMany()
                   .HasForeignKey(e => e.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.UpdatedBy)
                   .WithMany()
                   .HasForeignKey(e => e.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

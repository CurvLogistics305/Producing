using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Global;

namespace ProducingAPI.Configurations.EntityConfigs.Global
{
    public class AppFileConfiguration : IEntityTypeConfiguration<AppFile>
    {
        public void Configure(EntityTypeBuilder<AppFile> builder)
        {
            builder.HasKey(f => f.FileId);

            builder.HasOne(f => f.User)
                .WithMany(u => u.AppFiles)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(f => f.Document)
                .WithMany(d => d.Files)
                .HasForeignKey(f => f.DocumentId)
                .OnDelete(DeleteBehavior.Cascade); //SetNull = keeps files, change to Cascade to remove files
        }
    }
}

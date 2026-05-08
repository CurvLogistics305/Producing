using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportVersionConfiguration : BaseEntityConfiguration<ReportVersion>
    {
        public override void Configure(EntityTypeBuilder<ReportVersion> builder)
        {
            base.Configure(builder);

            builder.HasKey(v => v.ReportVersionId);

            builder.Property(v => v.VersionNumber)
                   .IsRequired();

            builder.Property(v => v.DefinitionSnapshotJson)
                   .IsRequired();

            builder.HasOne(v => v.Report)
                   .WithMany(r => r.Versions)
                   .HasForeignKey(v => v.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

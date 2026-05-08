using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportPermissionConfiguration : IEntityTypeConfiguration<ReportPermission>
    {
        public void Configure(EntityTypeBuilder<ReportPermission> builder)
        {
            builder.HasKey(p => p.ReportPermissionId);

            builder.Property(p => p.PermissionType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.RoleNamesCsv)
                   .HasMaxLength(500);

            builder.HasOne(p => p.Report)
                   .WithMany(r => r.Permissions)
                   .HasForeignKey(p => p.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.User)
                   .WithMany()
                   .HasForeignKey(p => p.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

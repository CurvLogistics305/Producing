using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Global.Groups;

namespace ProducingAPI.Configurations.EntityConfigs.Global.Groups
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            // Primary key
            builder.HasKey(g => g.GroupId);

            // Properties
            builder.Property(g => g.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(g => g.Description)
                   .HasMaxLength(500);

            builder.Property(g => g.Deleted)
                   .IsRequired();

            // Relationship with UserGroup (One-to-Many)
            builder.HasMany(g => g.UserGroups)
                   .WithOne(ug => ug.Group)
                   .HasForeignKey(ug => ug.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with CustomerGroup (One-to-Many)
            builder.HasMany(g => g.CustomerGroups)
                   .WithOne(cg => cg.Group)
                   .HasForeignKey(cg => cg.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

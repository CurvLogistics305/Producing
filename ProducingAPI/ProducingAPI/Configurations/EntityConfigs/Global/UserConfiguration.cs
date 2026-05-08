using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.Global;

namespace ProducingAPI.Configurations.EntityConfigs.Global
{
    public class UserConfiguration : BaseEntityConfiguration<User>// IEntityTypeConfiguration<User>
    {
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            base.Configure(builder);

            builder.HasKey(u => u.UserId);

            builder.Property(u => u.CommissionRate)
                .HasPrecision(5, 4)
                .HasDefaultValue(null);

            builder.Property(u => u.IsActive)
                   .HasDefaultValue(true);

            builder.HasOne(u => u.ContactInfo)
                   .WithMany()
                   .HasForeignKey(u => u.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

            // Configuring the relationship with UserGroup
            builder.HasMany(u => u.UserGroups)
                   .WithOne(ug => ug.User)
                   .HasForeignKey(ug => ug.UserId);

            //builder.HasMany(u => u.Documents)
            //       .WithOne(d => d.User)
            //       .HasForeignKey(d => d.UserId)
            //       .OnDelete(DeleteBehavior.Cascade);

            // Relationship with AppFile (One-to-Many)
            builder.HasMany(u => u.AppFiles)
                   .WithOne(f => f.User)  // Reference the navigation property in AppFile
                   .HasForeignKey(f => f.UserId)
                   .OnDelete(DeleteBehavior.Cascade); // Files are deleted when User is deleted
                   //.HasForeignKey(ug => ug.UserId)
                   //.OnDelete(DeleteBehavior.Restrict); // Keep UserGroups intact even if User is deleted
        }
    }
}
// Configuring relationships
//builder.HasMany(u => u.Emails)
//       .WithOne()
//       .HasForeignKey("UserId");

//builder.HasMany(u => u.Phones)
//       .WithOne()
//       .HasForeignKey("UserId");

//builder.HasMany(u => u.Addresses)
//       .WithOne()
//       .HasForeignKey("UserId");

//builder.Property(u => u.CreatedAt)
//       .HasDefaultValueSql("GETUTCDATE()");

//builder.HasOne(u => u.CreatedBy)
//       .WithMany()
//       .HasForeignKey(u => u.CreatedById)
//       .OnDelete(DeleteBehavior.Restrict); // Prevents cascade delete loops

//builder.HasOne(u => u.UpdatedBy)
//       .WithMany()
//       .HasForeignKey(u => u.UpdatedById)
//       .OnDelete(DeleteBehavior.Restrict);
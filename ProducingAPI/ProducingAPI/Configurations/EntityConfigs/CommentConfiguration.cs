using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;

namespace ProducingAPI.Configurations.EntityConfigs
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            // Set primary key
            builder.HasKey(c => c.CommentId);

            // Property configurations
            builder.Property(c => c.Message)
                .IsRequired()
                .HasMaxLength(1000); // Assuming a reasonable max length for the message field

            builder.Property(c => c.IsPrivate)
                .IsRequired();

            builder.Property(c => c.Posted)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(c => c.Edited)
                .HasColumnType("datetime")
                .IsRequired(false); // The edited date may not always be present initially

            // Foreign key relationship with User
            builder.HasOne(c => c.User)
                .WithMany() // Assuming User does not have a collection of Comments, if it does, add it here
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete if the User is deleted
        }
    }
}

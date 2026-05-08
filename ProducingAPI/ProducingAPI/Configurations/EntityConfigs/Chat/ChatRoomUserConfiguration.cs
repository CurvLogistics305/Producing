using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Chat;

namespace ProducingAPI.Configurations.EntityConfigs.Chat
{
    public class ChatRoomUserConfiguration : IEntityTypeConfiguration<ChatRoomUser>
    {
        public void Configure(EntityTypeBuilder<ChatRoomUser> builder)
        {
            builder.HasKey(cru => cru.Id);

            builder.HasOne(cru => cru.ChatRoom)
                   .WithMany(cr => cr.ChatRoomUsers)
                   .HasForeignKey(cru => cru.ChatRoomId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cru => cru.User)
                   .WithMany(u => u.ChatRoomUsers)
                   .HasForeignKey(cru => cru.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

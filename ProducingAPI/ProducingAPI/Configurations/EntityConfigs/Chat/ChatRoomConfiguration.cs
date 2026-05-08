using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Chat;

namespace ProducingAPI.Configurations.EntityConfigs.Chat
{
    public class ChatRoomConfiguration : IEntityTypeConfiguration<ChatRoom>
    {
        public void Configure(EntityTypeBuilder<ChatRoom> builder)
        {
            builder.HasKey(c => c.ChatRoomId);
            builder.Property(c => c.ChatRoomId)
                   .ValueGeneratedNever();
        }
    }
}

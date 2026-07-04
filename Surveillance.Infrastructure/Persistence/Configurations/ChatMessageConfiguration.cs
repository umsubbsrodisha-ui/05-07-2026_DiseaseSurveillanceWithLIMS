using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveillance.Domain.Entities;

namespace Surveillance.Infrastructure.Persistence.Configurations;

public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.MessageText)
            .HasMaxLength(4000);

        builder.Property(x => x.AttachmentFileName)
            .HasMaxLength(260);

        builder.Property(x => x.AttachmentStoredFileName)
            .HasMaxLength(260);

        builder.Property(x => x.AttachmentContentType)
            .HasMaxLength(200);

        builder.Property(x => x.AttachmentUrl)
            .HasMaxLength(600);

        builder.Property(x => x.SentAt)
            .IsRequired();

        builder.HasOne(x => x.ChatConversation)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ChatConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SenderUser)
            .WithMany()
            .HasForeignKey(x => x.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ChatConversationId, x.SentAt });
    }
}

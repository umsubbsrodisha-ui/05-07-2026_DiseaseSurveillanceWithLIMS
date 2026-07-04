using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveillance.Domain.Entities;

namespace Surveillance.Infrastructure.Persistence.Configurations;

public class ChatMessageReadReceiptConfiguration : IEntityTypeConfiguration<ChatMessageReadReceipt>
{
    public void Configure(EntityTypeBuilder<ChatMessageReadReceipt> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReadAt)
            .IsRequired();

        builder.HasOne(x => x.ChatMessage)
            .WithMany()
            .HasForeignKey(x => x.ChatMessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ChatMessageId, x.UserId })
            .IsUnique();
    }
}

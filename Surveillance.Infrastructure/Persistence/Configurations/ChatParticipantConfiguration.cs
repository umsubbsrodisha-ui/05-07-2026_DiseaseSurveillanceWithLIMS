using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveillance.Domain.Entities;

namespace Surveillance.Infrastructure.Persistence.Configurations;

public class ChatParticipantConfiguration : IEntityTypeConfiguration<ChatParticipant>
{
    public void Configure(EntityTypeBuilder<ChatParticipant> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.JoinedAt)
            .IsRequired();

        builder.HasOne(x => x.ChatConversation)
            .WithMany(x => x.Participants)
            .HasForeignKey(x => x.ChatConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ChatConversationId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => x.UserId);
    }
}

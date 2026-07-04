namespace Surveillance.Domain.Entities;

public class ChatParticipant
{
    public Guid Id { get; set; }

    public Guid ChatConversationId { get; set; }

    public ChatConversation ChatConversation { get; set; } = default!;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = default!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public bool IsAdmin { get; set; }
}

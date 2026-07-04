namespace Surveillance.Domain.Entities;

public class ChatConversation
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsGroup { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string CreatedByUserId { get; set; } = string.Empty;

    public ApplicationUser CreatedByUser { get; set; } = default!;

    public ICollection<ChatParticipant> Participants { get; set; } = new List<ChatParticipant>();

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

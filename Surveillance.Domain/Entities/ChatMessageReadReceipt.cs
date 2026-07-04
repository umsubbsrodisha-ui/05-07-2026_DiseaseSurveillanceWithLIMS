namespace Surveillance.Domain.Entities;

public class ChatMessageReadReceipt
{
    public Guid Id { get; set; }

    public Guid ChatMessageId { get; set; }

    public ChatMessage ChatMessage { get; set; } = default!;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = default!;

    public DateTime ReadAt { get; set; } = DateTime.UtcNow;
}

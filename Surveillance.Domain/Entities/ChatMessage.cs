namespace Surveillance.Domain.Entities;

public class ChatMessage
{
    public Guid Id { get; set; }

    public Guid ChatConversationId { get; set; }

    public ChatConversation ChatConversation { get; set; } = default!;

    public string SenderUserId { get; set; } = string.Empty;

    public ApplicationUser SenderUser { get; set; } = default!;

    public string MessageText { get; set; } = string.Empty;

    public string? AttachmentFileName { get; set; }

    public string? AttachmentStoredFileName { get; set; }

    public string? AttachmentContentType { get; set; }

    public long? AttachmentSizeBytes { get; set; }

    public string? AttachmentUrl { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }
}

namespace Surveillance.Application.DTOs;

public class ChatMessageDto
{
    public Guid Id { get; set; }

    public Guid ChatConversationId { get; set; }

    public string SenderUserId { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;

    public string MessageText { get; set; } = string.Empty;

    public string? AttachmentFileName { get; set; }

    public string? AttachmentContentType { get; set; }

    public long? AttachmentSizeBytes { get; set; }

    public string? AttachmentUrl { get; set; }

    public bool HasAttachment => !string.IsNullOrWhiteSpace(AttachmentUrl);

    public DateTime SentAt { get; set; }

    public bool IsMine { get; set; }
}

namespace Surveillance.Application.DTOs;

public class ChatConversationDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsGroup { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastMessageAt { get; set; }

    public string LastMessagePreview { get; set; } = string.Empty;

    public int ParticipantCount { get; set; }
}

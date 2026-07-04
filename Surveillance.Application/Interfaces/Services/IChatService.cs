using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services;

public interface IChatService
{
    Task<List<ChatUserDto>> GetAvailableUsersAsync(string currentUserId);

    Task<List<ChatConversationDto>> GetUserConversationsAsync(string currentUserId);

    Task<List<ChatMessageDto>> GetMessagesAsync(string currentUserId, Guid conversationId, int take = 100);

    Task<ChatConversationDto> CreateDirectConversationAsync(string currentUserId, string otherUserId);

    Task<ChatConversationDto> CreateGroupConversationAsync(
        string currentUserId,
        string title,
        IReadOnlyCollection<string> participantUserIds);

    Task<ChatMessageDto> SaveMessageAsync(
        string currentUserId,
        Guid conversationId,
        string messageText,
        Stream? attachmentStream = null,
        string? attachmentFileName = null,
        string? attachmentContentType = null,
        long? attachmentSizeBytes = null,
        CancellationToken cancellationToken = default);

    Task<bool> UserCanAccessConversationAsync(string currentUserId, Guid conversationId);
}

using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services;

public interface IChatMessageNotifier
{
    Task NotifyConversationMessageAsync(Guid conversationId, ChatMessageDto message);

    Task NotifyConversationUpdatedAsync(Guid conversationId, IEnumerable<string> participantUserIds);
}

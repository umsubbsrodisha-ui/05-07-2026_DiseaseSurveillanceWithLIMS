using Microsoft.AspNetCore.SignalR;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Infrastructure.Hubs;

namespace Surveillance.Infrastructure.Services;

public class ChatMessageNotifier : IChatMessageNotifier
{
    private readonly IHubContext<ChatHub> chatHubContext;

    public ChatMessageNotifier(IHubContext<ChatHub> chatHubContext)
    {
        this.chatHubContext = chatHubContext;
    }

    public async Task NotifyConversationMessageAsync(Guid conversationId, ChatMessageDto message)
    {
        await chatHubContext.Clients
            .Group(ChatGroups.Conversation(conversationId))
            .SendAsync("ReceiveMessage", message);
    }

    public async Task NotifyConversationUpdatedAsync(
        Guid conversationId,
        IEnumerable<string> participantUserIds)
    {
        var participantUserGroups = participantUserIds
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .Select(ChatGroups.User)
            .ToArray();

        if (participantUserGroups.Length == 0)
        {
            return;
        }

        await chatHubContext.Clients
            .Groups(participantUserGroups)
            .SendAsync("ConversationUpdated", conversationId);
    }
}

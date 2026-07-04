using Microsoft.AspNetCore.SignalR;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Hubs;

public class ChatHub : Hub
{
    private readonly IChatService chatService;

    public ChatHub(IChatService chatService)
    {
        this.chatService = chatService;
    }

    public async Task JoinUser(string currentUserId)
    {
        ValidateUserId(currentUserId);

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            ChatGroups.User(currentUserId));
    }

    public async Task JoinConversation(string currentUserId, Guid conversationId)
    {
        ValidateUserId(currentUserId);

        if (!await chatService.UserCanAccessConversationAsync(currentUserId, conversationId))
        {
            throw new HubException("You are not a participant in this conversation.");
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            ChatGroups.Conversation(conversationId));
    }

    public async Task SendMessage(string currentUserId, Guid conversationId, string messageText)
    {
        ValidateUserId(currentUserId);

        // ChatService saves the message and publishes it to SignalR groups.
        // Keeping the broadcast in one place avoids duplicate ReceiveMessage events.
        await chatService.SaveMessageAsync(currentUserId, conversationId, messageText);
    }

    private static void ValidateUserId(string currentUserId)
    {
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            throw new HubException("User is not authenticated.");
        }
    }
}

namespace Surveillance.Infrastructure.Hubs;

public static class ChatGroups
{
    public static string Conversation(Guid conversationId) => $"chat-conversation-{conversationId}";

    public static string User(string userId) => $"chat-user-{userId}";
}

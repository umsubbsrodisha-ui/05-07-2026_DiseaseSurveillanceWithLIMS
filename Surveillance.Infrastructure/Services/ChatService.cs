using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Infrastructure.Data;

namespace Surveillance.Infrastructure.Services;

public class ChatService : IChatService
{
    private const string AttachmentPreviewText = "[Attachment]";

    private readonly IDbContextFactory<AppDbContext> dbContextFactory;
    private readonly IChatMessageNotifier chatMessageNotifier;
    private readonly IWebHostEnvironment webHostEnvironment;

    public ChatService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        IChatMessageNotifier chatMessageNotifier,
        IWebHostEnvironment webHostEnvironment)
    {
        this.dbContextFactory = dbContextFactory;
        this.chatMessageNotifier = chatMessageNotifier;
        this.webHostEnvironment = webHostEnvironment;
    }

    public async Task<List<ChatUserDto>> GetAvailableUsersAsync(string currentUserId)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync();

        return await context.Users
            .AsNoTracking()
            .Where(x => x.Id != currentUserId)
            .OrderBy(x => x.UserName)
            .Select(x => new ChatUserDto
            {
                UserId = x.Id,
                UserName = x.UserName ?? string.Empty,
                Email = x.Email ?? string.Empty,
                FacilityId = x.FacilityId
            })
            .ToListAsync();
    }

    public async Task<List<ChatConversationDto>> GetUserConversationsAsync(string currentUserId)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync();

        return await context.Set<ChatConversation>()
            .AsNoTracking()
            .Where(x => x.Participants.Any(p => p.UserId == currentUserId))
            .Select(x => new ChatConversationDto
            {
                Id = x.Id,
                Title = x.IsGroup
                    ? x.Title
                    : x.Participants
                        .Where(p => p.UserId != currentUserId)
                        .Select(p => p.User.UserName ?? p.User.Email ?? "User")
                        .FirstOrDefault() ?? x.Title,
                IsGroup = x.IsGroup,
                CreatedAt = x.CreatedAt,
                LastMessageAt = x.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => (DateTime?)m.SentAt)
                    .FirstOrDefault(),
                LastMessagePreview = x.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => !string.IsNullOrWhiteSpace(m.MessageText)
                        ? m.MessageText
                        : m.AttachmentFileName ?? AttachmentPreviewText)
                    .FirstOrDefault() ?? string.Empty,
                ParticipantCount = x.Participants.Count
            })
            .OrderByDescending(x => x.LastMessageAt ?? x.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<ChatMessageDto>> GetMessagesAsync(
        string currentUserId,
        Guid conversationId,
        int take = 100)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync();

        await EnsureParticipantAsync(context, currentUserId, conversationId);

        return await context.Set<ChatMessage>()
            .AsNoTracking()
            .Where(x => x.ChatConversationId == conversationId && !x.IsDeleted)
            .OrderByDescending(x => x.SentAt)
            .Take(take)
            .OrderBy(x => x.SentAt)
            .Select(x => new ChatMessageDto
            {
                Id = x.Id,
                ChatConversationId = x.ChatConversationId,
                SenderUserId = x.SenderUserId,
                SenderName = x.SenderUser.UserName ?? x.SenderUser.Email ?? "User",
                MessageText = x.MessageText,
                AttachmentFileName = x.AttachmentFileName,
                AttachmentContentType = x.AttachmentContentType,
                AttachmentSizeBytes = x.AttachmentSizeBytes,
                AttachmentUrl = x.AttachmentUrl,
                SentAt = x.SentAt,
                IsMine = x.SenderUserId == currentUserId
            })
            .ToListAsync();
    }

    public async Task<ChatConversationDto> CreateDirectConversationAsync(
        string currentUserId,
        string otherUserId)
    {
        if (currentUserId == otherUserId)
        {
            throw new InvalidOperationException("Select another user to start a chat.");
        }

        await using var context = await dbContextFactory.CreateDbContextAsync();

        var existing = await context.Set<ChatConversation>()
            .Where(x => !x.IsGroup &&
                        x.Participants.Any(p => p.UserId == currentUserId) &&
                        x.Participants.Any(p => p.UserId == otherUserId))
            .Select(x => x.Id)
            .FirstOrDefaultAsync();

        if (existing != Guid.Empty)
        {
            return await GetConversationDtoAsync(context, currentUserId, existing);
        }

        var otherUserExists = await context.Users.AnyAsync(x => x.Id == otherUserId);
        if (!otherUserExists)
        {
            throw new InvalidOperationException("Selected user was not found.");
        }

        var conversation = new ChatConversation
        {
            Id = Guid.NewGuid(),
            Title = "Direct Chat",
            IsGroup = false,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = currentUserId,
            Participants =
            {
                new ChatParticipant
                {
                    Id = Guid.NewGuid(),
                    UserId = currentUserId,
                    IsAdmin = true,
                    JoinedAt = DateTime.UtcNow
                },
                new ChatParticipant
                {
                    Id = Guid.NewGuid(),
                    UserId = otherUserId,
                    JoinedAt = DateTime.UtcNow
                }
            }
        };

        context.Set<ChatConversation>().Add(conversation);
        await context.SaveChangesAsync();

        await chatMessageNotifier.NotifyConversationUpdatedAsync(
            conversation.Id,
            new[] { currentUserId, otherUserId });

        return await GetConversationDtoAsync(context, currentUserId, conversation.Id);
    }

    public async Task<ChatConversationDto> CreateGroupConversationAsync(
        string currentUserId,
        string title,
        IReadOnlyCollection<string> participantUserIds)
    {
        var selectedUsers = participantUserIds
            .Where(x => !string.IsNullOrWhiteSpace(x) && x != currentUserId)
            .Distinct()
            .ToList();

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidOperationException("Group name is required.");
        }

        if (selectedUsers.Count == 0)
        {
            throw new InvalidOperationException("Select at least one user for the group.");
        }

        await using var context = await dbContextFactory.CreateDbContextAsync();

        var existingUserCount = await context.Users
            .CountAsync(x => selectedUsers.Contains(x.Id));

        if (existingUserCount != selectedUsers.Count)
        {
            throw new InvalidOperationException("One or more selected users were not found.");
        }

        var conversation = new ChatConversation
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            IsGroup = true,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = currentUserId,
            Participants =
            {
                new ChatParticipant
                {
                    Id = Guid.NewGuid(),
                    UserId = currentUserId,
                    IsAdmin = true,
                    JoinedAt = DateTime.UtcNow
                }
            }
        };

        foreach (var userId in selectedUsers)
        {
            conversation.Participants.Add(new ChatParticipant
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                JoinedAt = DateTime.UtcNow
            });
        }

        context.Set<ChatConversation>().Add(conversation);
        await context.SaveChangesAsync();

        var participantIds = selectedUsers
            .Append(currentUserId)
            .Distinct()
            .ToArray();

        await chatMessageNotifier.NotifyConversationUpdatedAsync(
            conversation.Id,
            participantIds);

        return await GetConversationDtoAsync(context, currentUserId, conversation.Id);
    }

    public async Task<ChatMessageDto> SaveMessageAsync(
        string currentUserId,
        Guid conversationId,
        string messageText,
        Stream? attachmentStream = null,
        string? attachmentFileName = null,
        string? attachmentContentType = null,
        long? attachmentSizeBytes = null,
        CancellationToken cancellationToken = default)
    {
        var trimmedMessage = messageText.Trim();
        var hasAttachment = attachmentStream != null && !string.IsNullOrWhiteSpace(attachmentFileName);

        if (string.IsNullOrWhiteSpace(trimmedMessage) && !hasAttachment)
        {
            throw new InvalidOperationException("Message cannot be blank unless a file is attached.");
        }

        await using var context = await dbContextFactory.CreateDbContextAsync();

        await EnsureParticipantAsync(context, currentUserId, conversationId);

        var attachment = hasAttachment
            ? await SaveAttachmentAsync(
                attachmentStream!,
                attachmentFileName!,
                attachmentContentType,
                cancellationToken)
            : null;

        var message = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ChatConversationId = conversationId,
            SenderUserId = currentUserId,
            MessageText = trimmedMessage,
            AttachmentFileName = attachment?.FileName,
            AttachmentStoredFileName = attachment?.StoredFileName,
            AttachmentContentType = attachment?.ContentType,
            AttachmentSizeBytes = attachmentSizeBytes,
            AttachmentUrl = attachment?.Url,
            SentAt = DateTime.UtcNow
        };

        context.Set<ChatMessage>().Add(message);
        await context.SaveChangesAsync(cancellationToken);

        var senderName = await context.Users
            .Where(x => x.Id == currentUserId)
            .Select(x => x.UserName ?? x.Email ?? "User")
            .FirstAsync(cancellationToken);

        var dto = new ChatMessageDto
        {
            Id = message.Id,
            ChatConversationId = conversationId,
            SenderUserId = currentUserId,
            SenderName = senderName,
            MessageText = message.MessageText,
            AttachmentFileName = message.AttachmentFileName,
            AttachmentContentType = message.AttachmentContentType,
            AttachmentSizeBytes = message.AttachmentSizeBytes,
            AttachmentUrl = message.AttachmentUrl,
            SentAt = message.SentAt,
            IsMine = true
        };

        var participantUserIds = await context.Set<ChatParticipant>()
            .AsNoTracking()
            .Where(x => x.ChatConversationId == conversationId)
            .Select(x => x.UserId)
            .ToArrayAsync(cancellationToken);

        await chatMessageNotifier.NotifyConversationMessageAsync(conversationId, dto);

        await chatMessageNotifier.NotifyConversationUpdatedAsync(
            conversationId,
            participantUserIds);

        return dto;
    }

    public async Task<bool> UserCanAccessConversationAsync(
        string currentUserId,
        Guid conversationId)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync();

        return await context.Set<ChatParticipant>()
            .AnyAsync(x => x.ChatConversationId == conversationId &&
                           x.UserId == currentUserId);
    }

    private static async Task EnsureParticipantAsync(
        AppDbContext context,
        string currentUserId,
        Guid conversationId)
    {
        var isParticipant = await context.Set<ChatParticipant>()
            .AnyAsync(x => x.ChatConversationId == conversationId &&
                           x.UserId == currentUserId);

        if (!isParticipant)
        {
            throw new InvalidOperationException("You are not a participant in this conversation.");
        }
    }

    private static async Task<ChatConversationDto> GetConversationDtoAsync(
        AppDbContext context,
        string currentUserId,
        Guid conversationId)
    {
        return await context.Set<ChatConversation>()
            .AsNoTracking()
            .Where(x => x.Id == conversationId)
            .Select(x => new ChatConversationDto
            {
                Id = x.Id,
                Title = x.IsGroup
                    ? x.Title
                    : x.Participants
                        .Where(p => p.UserId != currentUserId)
                        .Select(p => p.User.UserName ?? p.User.Email ?? "User")
                        .FirstOrDefault() ?? x.Title,
                IsGroup = x.IsGroup,
                CreatedAt = x.CreatedAt,
                LastMessageAt = x.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => (DateTime?)m.SentAt)
                    .FirstOrDefault(),
                LastMessagePreview = x.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => !string.IsNullOrWhiteSpace(m.MessageText)
                        ? m.MessageText
                        : m.AttachmentFileName ?? AttachmentPreviewText)
                    .FirstOrDefault() ?? string.Empty,
                ParticipantCount = x.Participants.Count
            })
            .FirstAsync();
    }

    private async Task<ChatAttachmentInfo> SaveAttachmentAsync(
        Stream attachmentStream,
        string attachmentFileName,
        string? attachmentContentType,
        CancellationToken cancellationToken)
    {
        var safeFileName = SanitizeFileName(attachmentFileName);
        var extension = Path.GetExtension(safeFileName);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var uploadRoot = Path.Combine(webHostEnvironment.WebRootPath, "uploads", "chat");

        Directory.CreateDirectory(uploadRoot);

        var destinationPath = Path.Combine(uploadRoot, storedFileName);
        await using var destination = File.Create(destinationPath);
        await attachmentStream.CopyToAsync(destination, cancellationToken);

        return new ChatAttachmentInfo(
            safeFileName,
            storedFileName,
            string.IsNullOrWhiteSpace(attachmentContentType)
                ? "application/octet-stream"
                : attachmentContentType,
            $"/uploads/chat/{storedFileName}");
    }

    private static string SanitizeFileName(string fileName)
    {
        var safeFileName = Path.GetFileName(fileName);

        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            safeFileName = safeFileName.Replace(invalidChar, '_');
        }

        return string.IsNullOrWhiteSpace(safeFileName)
            ? "attachment"
            : safeFileName;
    }

    private sealed record ChatAttachmentInfo(
        string FileName,
        string StoredFileName,
        string ContentType,
        string Url);
}

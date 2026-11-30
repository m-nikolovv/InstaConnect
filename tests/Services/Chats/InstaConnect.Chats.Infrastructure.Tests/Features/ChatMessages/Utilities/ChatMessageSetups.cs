using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.ValueObjects;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(chatMessage.Id, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			ChatMessageId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			ChatMessage chatMessage,
			ChatId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}

		public async Task SetupAddChatMessageCacheAsync(
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageCacheAsync(chat, chatMessages, chat.Id.ParticipantOneId, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			ChatMessage chatMessage,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}

		public async Task SetupUpdateChatMessageCacheAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateChatMessageCacheAsync(chatMessage, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}

		public async Task SetupDeleteChatMessageCacheAsync(
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageCacheAsync(chat, chatMessage, chatMessages, chatMessage.Id.Id.ParticipantOneId, cancellationToken);
		}
	}

}

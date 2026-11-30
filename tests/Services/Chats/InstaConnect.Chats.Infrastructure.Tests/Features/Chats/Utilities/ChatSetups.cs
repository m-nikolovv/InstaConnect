using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.ValueObjects;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;

using Microsoft.Extensions.DependencyInjection;

namespace InstaConnect.Chats.Infrastructure.Tests.Features.Chats.Utilities;

public static class ChatSetups
{
	extension(IServiceScope serviceScope)
	{
		public async Task<ChatResponse?> GetCacheByIdAsync(
			Chat chat,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(chat.Id, chat.Id.ParticipantOneId, cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			ChatId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task SetupDeleteChatCacheAsync(
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatCacheAsync(chat, chatMessages, chat.Id.ParticipantOneId, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			Chat chat,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, chat.Id.ParticipantOneId, cancellationToken);
		}
	}

}

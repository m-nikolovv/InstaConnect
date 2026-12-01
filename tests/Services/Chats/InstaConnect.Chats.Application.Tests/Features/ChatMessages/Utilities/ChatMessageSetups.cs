using InstaConnect.Chats.Application.Features.ChatMessages.Models;
using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Entities;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;

namespace InstaConnect.Chats.Application.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<ChatMessage?> GetByIdAsync(
		ChatMessageIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new ChatMessageId(
							   new(
								   new(id.ParticipantOneId),
								   new(id.ParticipantTwoId)),
							   id.MessageId),
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			AddChatMessageCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			UpdateChatMessageCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			UpdateChatMessageCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.ParticipantOneId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			DeleteChatMessageCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.ParticipantOneId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			GetChatMessageByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.CurrentUserId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			AddChatMessageCommandRequest request,
			ChatId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			DeleteChatMessageCommandRequest request,
			ChatId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddChatMessageCommandRequest request,
			User participantOne,
			User participantTwo,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageAsync(participantOne, participantTwo, chat, cancellationToken);
		}

		public async Task SetupAddCacheAsync(
			AddChatMessageCommandRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageCacheAsync(chat, chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatCacheAsync(
			AddChatMessageCommandRequest request,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatCacheAsync(
			DeleteChatMessageCommandRequest request,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, request.ParticipantOneId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteChatMessageCommandRequest request,
			User participantOne,
			User participantTwo,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageAsync(participantOne, participantTwo, chat, chatMessage, chatMessageImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteChatMessageCommandRequest request,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageCacheAsync(chat, chatMessage, chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			DeleteChatMessageCommandRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			UpdateChatMessageCommandRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllChatMessagesQueryRequest request,
			ICollection<User> participantOnes,
			ICollection<User> participantTwos,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetAllChatMessagesAsync(participantOnes, participantTwos, chats, chatMessages, chatMessageImages, cancellationToken);
		}

		public async Task SetupGetByIdAsync(
			GetChatMessageByIdQueryRequest request,
			User participantOne,
			User participantTwo,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupGetChatMessageByIdAsync(participantOne, participantTwo, chat, chatMessages, chatMessageImages, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateChatMessageCommandRequest request,
			User participantOne,
			User participantTwo,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateChatMessageAsync(participantOne, participantTwo, chat, chatMessage, chatMessageImages, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateChatMessageCommandRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			AddChatMessageCommandRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			DeleteChatMessageCommandRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			AddChatMessageCommandRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			DeleteChatMessageCommandRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.ParticipantOneId, cancellationToken);
		}
	}
}

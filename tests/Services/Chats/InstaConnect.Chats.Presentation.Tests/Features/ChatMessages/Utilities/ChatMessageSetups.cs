using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Entities;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Controllers.v1;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public ChatMessageCommandController GetChatMessageCommandController()
		{
			return serviceProvider.GetRequiredService<ChatMessageCommandController>();
		}

		public ChatMessageQueryController GetChatMessageQueryController()
		{
			return serviceProvider.GetRequiredService<ChatMessageQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public ChatMessageCommandController GetChatMessageCommandController()
		{
			return serviceScope.ServiceProvider.GetChatMessageCommandController();
		}

		public ChatMessageQueryController GetChatMessageQueryController()
		{
			return serviceScope.ServiceProvider.GetChatMessageQueryController();
		}

		internal async Task<ChatMessage?> GetByIdAsync(
		ChatMessageIdApiResponse id,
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
			AddChatMessageApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			UpdateChatMessageApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			ActionResult<AddChatMessageApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<ChatMessage?> GetByIdAsync(
			ActionResult<UpdateChatMessageApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			UpdateChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.ParticipantOneId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			DeleteChatMessageApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.ParticipantOneId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			GetChatMessageByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatMessageId(new ChatId(new UserId(request.CurrentUserId), new UserId(request.ParticipantTwoId)), request.MessageId), new UserId(request.CurrentUserId), cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			AddChatMessageApiRequest request,
			ChatId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			DeleteChatMessageApiRequest request,
			ChatId id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(id, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task SetupAddAsync(
			AddChatMessageApiRequest request,
			User participantOne,
			User participantTwo,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageAsync(participantOne, participantTwo, chat, cancellationToken);
		}

		public async Task SetupAddCacheAsync(
			AddChatMessageApiRequest request,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageCacheAsync(chat, chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatCacheAsync(
			AddChatMessageApiRequest request,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatCacheAsync(
			DeleteChatMessageApiRequest request,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, request.ParticipantOneId, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteChatMessageApiRequest request,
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
			DeleteChatMessageApiRequest request,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageCacheAsync(chat, chatMessage, chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			DeleteChatMessageApiRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task SetupGetAllAsync(
			GetAllChatMessagesApiRequest request,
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
			GetChatMessageByIdApiRequest request,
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
			UpdateChatMessageApiRequest request,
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
			UpdateChatMessageApiRequest request,
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateChatMessageCacheAsync(chatMessage, request.ParticipantOneId, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			AddChatMessageApiRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			DeleteChatMessageApiRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.ParticipantOneId), cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			AddChatMessageApiRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.ParticipantOneId, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			DeleteChatMessageApiRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.ParticipantOneId, cancellationToken);
		}
	}
}

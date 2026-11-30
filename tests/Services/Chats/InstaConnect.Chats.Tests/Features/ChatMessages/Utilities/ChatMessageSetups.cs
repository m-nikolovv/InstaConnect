using InstaConnect.Chats.Domain.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Infrastructure.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Tests.Features.ChatMessageImages.Utilities;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Utilities;

public static class ChatMessageSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IChatMessageQueryRepository GetMessageQueryRepository()
		{
			return serviceProvider.GetRequiredService<IChatMessageQueryRepository>();
		}

		public IChatMessageCommandRepository GetMessageCommandRepository()
		{
			return serviceProvider.GetRequiredService<IChatMessageCommandRepository>();
		}

		public IChatMessageIncludeBuilderFactory GetMessageIncludeBuilderFactory()
		{
			return serviceProvider.GetRequiredService<IChatMessageIncludeBuilderFactory>();
		}

		public IChatMessageCollection GetMessageCollection()
		{
			return serviceProvider.GetRequiredService<IChatMessageCollection>();
		}

		public IChatMessageCacheHandler GetMessageCacheHandler()
		{
			return serviceProvider.GetRequiredService<IChatMessageCacheHandler>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IChatMessageQueryRepository GetMessageQueryRepository()
		{
			return serviceScope.ServiceProvider.GetMessageQueryRepository();
		}

		public IChatMessageCommandRepository GetMessageCommandRepository()
		{
			return serviceScope.ServiceProvider.GetMessageCommandRepository();
		}

		public IChatMessageIncludeBuilderFactory GetMessageIncludeBuilderFactory()
		{
			return serviceScope.ServiceProvider.GetMessageIncludeBuilderFactory();
		}

		public IChatMessageCacheHandler GetMessageCacheHandler()
		{
			return serviceScope.ServiceProvider.GetMessageCacheHandler();
		}

		public async Task<ChatMessage?> GetByIdAsync(
			ChatMessageId id,
			CancellationToken cancellationToken)
		{
			var include = serviceScope.GetIncludeBuilderFactory().Create().WithParticipantOne().WithParticipantTwo().Build();
			var messageInclude = serviceScope.GetMessageIncludeBuilderFactory().Create().WithSender().WithChat(include).WithChatMessageImages().Build();

			return (await serviceScope.GetMessageCommandRepository().GetByIdAsync(id, messageInclude, cancellationToken)).SetSender().SetChat().SetChatMessageImages();
		}

		public async Task<ICollection<ChatMessage>> GetByIdRangeAsync(
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			var include = serviceScope.GetIncludeBuilderFactory().Create().WithParticipantOne().WithParticipantTwo().Build();
			var messageInclude = serviceScope.GetMessageIncludeBuilderFactory().Create().WithSender().WithChat(include).WithChatMessageImages().Build();

			return (await serviceScope.GetMessageCommandRepository().GetByIdRangeAsync(ids, messageInclude, cancellationToken)).SetSender().SetChat().SetChatMessageImages();
		}

		public async Task AddAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetMessageCommandRepository().AddAsync(chatMessage, cancellationToken);
		}

		public async Task AddRangeAsync(
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetMessageCommandRepository().AddRangeAsync(chatMessages, cancellationToken);
		}

		public async Task UpdateAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetMessageCommandRepository().UpdateAsync(chatMessage, cancellationToken);
			await serviceScope.GetMessageCacheHandler().DeleteAsync(chatMessage.Id, cancellationToken);
		}

		public async Task DeleteAsync(
			ChatMessage chatMessage,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetMessageCommandRepository().DeleteAsync(chatMessage, cancellationToken);
			await serviceScope.GetCacheHandler().DeleteResponseAsync(chatMessage.Id.Id, cancellationToken);
			await serviceScope.GetMessageCacheHandler().DeleteAsync(chatMessage.Id, cancellationToken);
		}

		public async Task DeleteRangeAsync(
			IEnumerable<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			foreach (var chatMessage in chatMessages)
			{
				await serviceScope.GetMessageCommandRepository().DeleteAsync(chatMessage, cancellationToken);
				await serviceScope.GetCacheHandler().DeleteResponseAsync(chatMessage.Id.Id, cancellationToken);
				await serviceScope.GetMessageCacheHandler().DeleteAsync(chatMessage.Id, cancellationToken);
			}
		}

		public async Task<ChatMessageResponse?> GetCacheByIdAsync(
			ChatMessageId id,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetMessageCacheHandler().GetByIdAsync(id, currentUserId, cancellationToken);
		}

		public async Task SetupAddChatMessageAsync(
			User participantOne,
			User participantTwo,
			Chat chat,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(participantOne, cancellationToken);
			await serviceScope.AddAsync(participantTwo, cancellationToken);
			await serviceScope.AddAsync(chat, cancellationToken);
		}

		public async Task SetupAddChatMessageCacheAsync(
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, currentUserId, cancellationToken);
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, currentUserId, cancellationToken);
		}

		public async Task SetupAddChatMessageCacheAsync(
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupAddChatMessageCacheAsync(chat, chatMessages, currentUserId.Id, cancellationToken);
		}

		public async Task SetupDeleteChatMessageAsync(
			User participantOne,
			User participantTwo,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(participantOne, cancellationToken);
			await serviceScope.AddAsync(participantTwo, cancellationToken);
			await serviceScope.AddAsync(chat, cancellationToken);
			await serviceScope.AddAsync(chatMessage, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessageImages, cancellationToken);
		}

		public async Task SetupDeleteChatMessageCacheAsync(
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessage> chatMessages,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheAsync(chat, currentUserId, cancellationToken);
			await serviceScope.AddChatMessageCacheAsync(chatMessage, currentUserId, cancellationToken);
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, currentUserId, cancellationToken);
		}

		public async Task SetupDeleteChatMessageCacheAsync(
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessage> chatMessages,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteChatMessageCacheAsync(chat, chatMessage, chatMessages, currentUserId.Id, cancellationToken);
		}

		public async Task SetupGetAllChatMessagesAsync(
			ICollection<User> participantOnes,
			ICollection<User> participantTwos,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(participantOnes, cancellationToken);
			await serviceScope.AddRangeAsync(participantTwos, cancellationToken);
			await serviceScope.AddRangeAsync(chats, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessages, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessageImages, cancellationToken);
		}

		public async Task SetupGetChatMessageByIdAsync(
			User participantOne,
			User participantTwo,
			Chat chat,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(participantOne, cancellationToken);
			await serviceScope.AddAsync(participantTwo, cancellationToken);
			await serviceScope.AddAsync(chat, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessages, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessageImages, cancellationToken);
		}

		public async Task SetupUpdateChatMessageAsync(
			User participantOne,
			User participantTwo,
			Chat chat,
			ChatMessage chatMessage,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(participantOne, cancellationToken);
			await serviceScope.AddAsync(participantTwo, cancellationToken);
			await serviceScope.AddAsync(chat, cancellationToken);
			await serviceScope.AddAsync(chatMessage, cancellationToken);
			await serviceScope.AddRangeAsync(chatMessageImages, cancellationToken);
		}

		public async Task SetupUpdateChatMessageCacheAsync(
			ChatMessage chatMessage,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, currentUserId, cancellationToken);
		}

		public async Task SetupUpdateChatMessageCacheAsync(
			ChatMessage chatMessage,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateChatMessageCacheAsync(chatMessage, currentUserId.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			ChatMessage chatMessage,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetMessageCacheHandler().AddAsync(chatMessage.ToFullResponse(), new(currentUserId), cancellationToken);
		}

		public async Task AddChatMessageCacheAsync(
			ChatMessage chatMessage,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheAsync(chatMessage, currentUserId.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			ICollection<ChatMessage> chatMessages,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			var responses = chatMessages.ToFullResponse();

			await serviceScope.GetMessageCacheHandler().AddRangeAsync(responses, new(currentUserId), cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			ICollection<ChatMessage> chatMessages,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, currentUserId.Id, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			IEnumerable<ChatMessageId> ids,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetMessageCacheHandler().GetByIdRangeAsync(ids, currentUserId, cancellationToken);
		}
	}
}

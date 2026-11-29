using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Chats.Domain.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceProvider.GetRequiredService<IUserCommandService>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserCommandService GetUserCommandService()
		{
			return serviceScope.ServiceProvider.GetUserCommandService();
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			UpdateUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task<UserResponse?> GetUserCacheByIdAsync(
			DeleteUserCommand command,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetUserCacheByIdAsync(command.Id, command.Id, cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommand command,
			User user,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, chats, chatMessages, chatMessageImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommand command,
			User user,
			ICollection<Chat> userChats,
			ICollection<ChatMessage> userChatsChatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, userChats, userChatsChatMessages, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, command.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommand command,
			User user,
			ICollection<Chat> userChats,
			ICollection<ChatMessage> userChatsChatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, userChats, userChatsChatMessages, command.Id, cancellationToken);
		}

		public async Task<ICollection<ChatResponse>> GetChatCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<ChatId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetChatCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<ChatResponse>> GetChatCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<ChatId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetChatCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddChatCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<Chat> chats,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheRangeAsync(chats, command.Id, cancellationToken);
		}

		public async Task AddChatCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<Chat> chats,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheRangeAsync(chats, command.Id, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetChatMessageCacheByIdRangeAsync(
			UpdateUserCommand command,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetChatMessageCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetChatMessageCacheByIdRangeAsync(
			DeleteUserCommand command,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetChatMessageCacheByIdRangeAsync(ids, command.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			UpdateUserCommand command,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, command.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			DeleteUserCommand command,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, command.Id, cancellationToken);
		}
	}
}

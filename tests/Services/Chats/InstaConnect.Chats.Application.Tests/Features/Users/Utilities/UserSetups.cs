using InstaConnect.Chats.Application.Features.Users.Models;
using InstaConnect.Chats.Domain.Features.ChatMessageImages.Models.Entities;
using InstaConnect.Chats.Domain.Features.ChatMessages.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.Responses;
using InstaConnect.Chats.Domain.Features.Chats.Models.ValueObjects;
using InstaConnect.Chats.Domain.Features.Users.Models.Responses;

namespace InstaConnect.Chats.Application.Tests.Features.Users.Utilities;

public static class UserSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<User?> GetByIdAsync(
		UserIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserId(id.Id),
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			AddUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<User?> GetByIdAsync(
			UpdateUserCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			UpdateUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task<UserResponse?> GetCacheByIdAsync(
			DeleteUserCommandRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new UserId(request.Id), new UserId(request.Id), cancellationToken);
		}

		public async Task SetupDeleteAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			ICollection<ChatMessageImage> chatMessageImages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserAsync(user, chats, chatMessages, chatMessageImages, cancellationToken);
		}

		public async Task SetupDeleteCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserCacheAsync(user, chats, chatMessages, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			DeleteUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task AddUserCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserCacheAsync(user, request.Id, cancellationToken);
		}

		public async Task SetupUpdateAsync(
			UpdateUserCommandRequest request,
			User user,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserAsync(user, cancellationToken);
		}

		public async Task SetupUpdateCacheAsync(
			UpdateUserCommandRequest request,
			User user,
			ICollection<Chat> chats,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupUpdateUserCacheAsync(user, chats, chatMessages, request.Id, cancellationToken);
		}

		public async Task<ICollection<ChatResponse>> GetCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<ChatId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task<ICollection<ChatResponse>> GetCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<ChatId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			UpdateUserCommandRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task<ICollection<ChatMessageResponse>> GetCacheByIdRangeAsync(
			DeleteUserCommandRequest request,
			IEnumerable<ChatMessageId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdRangeAsync(ids, new UserId(request.Id), cancellationToken);
		}

		public async Task AddChatCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<Chat> chats,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheRangeAsync(chats, request.Id, cancellationToken);
		}

		public async Task AddChatCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<Chat> chats,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatCacheRangeAsync(chats, request.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			UpdateUserCommandRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.Id, cancellationToken);
		}

		public async Task AddChatMessageCacheRangeAsync(
			DeleteUserCommandRequest request,
			ICollection<ChatMessage> chatMessages,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddChatMessageCacheRangeAsync(chatMessages, request.Id, cancellationToken);
		}
	}
}

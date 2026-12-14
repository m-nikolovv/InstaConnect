using InstaConnect.Chats.Infrastructure.Tests.Features.Users.Utilities;

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class DeleteUserCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public DeleteUserCommandRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupDeleteUserAsync(
			ParticipantOne,
			Chats,
			ChatMessages,
			ChatMessageImages,
			CancellationToken);
		await ServiceScope.SetupDeleteUserCacheAsync(
			ParticipantOne,
			Chats,
			ChatMessages,
			CancellationToken);
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUser_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(ParticipantOne, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserChats_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(ParticipantOne, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserChats_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var userChats = await ServiceScope.GetByIdRangeAsync(ParticipantOneChatIds, CancellationToken);

		// Assert
		userChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserChatsChatMessages_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var userChatsChatMessages = await ServiceScope.GetByIdRangeAsync(ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		userChatsChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserChatsChatMessagesChatMessageImages_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var userChatsChatMessagesChatMessageImages = await ServiceScope.GetByIdRangeAsync(ParticipantOneChatsChatMessagesChatMessageImageIds, CancellationToken);

		// Assert
		userChatsChatMessagesChatMessageImages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserChatMessages_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var userChatMessages = await ServiceScope.GetByIdRangeAsync(ParticipantOneChatMessageIds, CancellationToken);

		// Assert
		userChatMessages.ShouldBeEmpty();
	}

	[Fact]
	public async Task DeleteAsync_ShouldDeleteUserChatMessagesChatMessageImages_WhenCommandIsValid()
	{
		// Act
		await Repository.DeleteAsync(ParticipantOne, CancellationToken);
		var userChatMessagesChatMessageImages = await ServiceScope.GetByIdRangeAsync(ParticipantOneChatMessagesChatMessageImageIds, CancellationToken);

		// Assert
		userChatMessagesChatMessageImages.ShouldBeEmpty();
	}
}

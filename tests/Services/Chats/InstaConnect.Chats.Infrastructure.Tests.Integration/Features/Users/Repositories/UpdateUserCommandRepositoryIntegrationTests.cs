using InstaConnect.Chats.Infrastructure.Tests.Features.Users.Utilities;
using InstaConnect.Chats.Tests.Features.Users.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class UpdateUserCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public UpdateUserCommandRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupUpdateUserAsync(ParticipantOnes, CancellationToken);
		await ServiceScope.SetupUpdateUserCacheAsync(
			ParticipantOne,
			Chats,
			ChatMessages,
			CancellationToken);
	}

	[Fact]
	public async Task UpdateAsync_ShouldUpdateUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = ParticipantOneBuilderFactory.Create().WithId(ParticipantOneId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(updatedUser);
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUser_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = ParticipantOneBuilderFactory.Create().WithId(ParticipantOneId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUser = await ServiceScope.GetCacheByIdAsync(updatedUser, CancellationToken);

		// Assert
		cachedUser.ShouldBeNull();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChats_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = ParticipantOneBuilderFactory.Create().WithId(ParticipantOneId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserChats = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, ParticipantOneChatIds, CancellationToken);

		// Assert
		cachedUserChats.ShouldBeEmpty();
	}

	[Fact]
	public async Task UpdateAsync_ShouldDeleteCachedUserChatsChatMessages_WhenCommandIsValid()
	{
		// Arrange
		var updatedUser = ParticipantOneBuilderFactory.Create().WithId(ParticipantOneId).Build();

		// Act
		await Repository.UpdateAsync(updatedUser, CancellationToken);
		var cachedUserChatsChatMessages = await ServiceScope.GetCacheByIdRangeAsync(updatedUser, ParticipantOneChatsChatMessageIds, CancellationToken);

		// Assert
		cachedUserChatsChatMessages.ShouldBeEmpty();
	}
}

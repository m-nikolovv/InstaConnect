using InstaConnect.Chats.Infrastructure.Tests.Features.ChatMessages.Utilities;
using InstaConnect.Chats.Tests.Features.ChatMessages.Assertions;

namespace InstaConnect.Chats.Infrastructure.Tests.Integration.Features.ChatMessages.Repositories;

public class AddChatMessageCommandRepositoryIntegrationTests : BaseChatMessageInfrastructureCommandIntegrationTest
{
	public AddChatMessageCommandRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddChatMessageAsync(
			ParticipantOne,
			ParticipantTwo,
			Chat,
			CancellationToken);
		await ServiceScope.SetupAddChatMessageCacheAsync(Chat, ChatMessages, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldAddChatMessage_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(ChatMessage, CancellationToken);
		var chatMessage = await ServiceScope.GetByIdAsync(ChatMessageId, CancellationToken);

		// Assert
		chatMessage.ShouldSatisfy(ChatMessage);
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedChat_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(ChatMessage, CancellationToken);
		var cachedChat = await ServiceScope.GetChatCacheByIdAsync(ChatMessage, CancellationToken);

		// Assert
		cachedChat.ShouldBeNull();
	}

	[Fact]
	public async Task AddAsync_ShouldDeleteCachedChatChatMessages_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(ChatMessage, CancellationToken);
		var cachedChatChatMessages = await ServiceScope.GetChatMessageCacheByIdRangeAsync(ChatMessage, ChatChatMessageIds, CancellationToken);

		// Assert
		cachedChatChatMessages.ShouldBeEmpty();
	}
}

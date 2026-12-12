using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Extensions;
using InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Tests.Features.ChatMessages.Extensions;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Utilities;

public abstract class BaseChatMessagePresentationCommandFunctionalTest : BaseChatMessageWebCommandTest
{
	protected IChatMessageApiClient ApiClient { get; }

	protected IChatMessageEventClient MessageEventClient { get; }

	protected IChatMessageNotificationClient MessageNotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseChatMessagePresentationCommandFunctionalTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateMessageApiClient();
		MessageEventClient = webApplicationFactory.CreateMessageEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		MessageNotificationClient = webApplicationFactory.CreateMessageNotificationClient(ParticipantTwoId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await MessageEventClient.StartAsync(CancellationToken);
		await MessageNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await MessageEventClient.StopAsync(CancellationToken);
		await MessageNotificationClient.StopAsync(CancellationToken);
	}
}

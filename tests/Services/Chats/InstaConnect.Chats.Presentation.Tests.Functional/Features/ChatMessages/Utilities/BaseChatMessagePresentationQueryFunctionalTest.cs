using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Extensions;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Utilities;

public abstract class BaseChatMessagePresentationQueryFunctionalTest : BaseChatMessageWebQueryTest
{
	protected IChatMessageApiClient ApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseChatMessagePresentationQueryFunctionalTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateMessageApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}

using InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Helpers;
using InstaConnect.Chats.Tests.Features.Common.Utilities;
using InstaConnect.Common.Presentation.Tests.Features.Helpers;

namespace InstaConnect.Chats.Presentation.Tests.Features.ChatMessages.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatMessageApiClient CreateMessageApiClient()
		{
			return new ChatMessageApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

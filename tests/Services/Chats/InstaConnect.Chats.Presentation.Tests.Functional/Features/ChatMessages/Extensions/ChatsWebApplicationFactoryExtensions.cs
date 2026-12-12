using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Helpers;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.ChatMessages.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatMessageApiClient CreateMessageApiClient()
		{
			return new ChatMessageApiClient(webApplicationFactory.CreateClient());
		}
	}
}

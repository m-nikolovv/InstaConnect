using InstaConnect.Chats.Presentation.Tests.Features.Chats.Abstractions;
using InstaConnect.Chats.Presentation.Tests.Features.Chats.Helpers;
using InstaConnect.Chats.Tests.Features.Common.Utilities;
using InstaConnect.Common.Presentation.Tests.Features.Helpers;

namespace InstaConnect.Chats.Presentation.Tests.Features.Chats.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatApiClient CreateApiClient()
		{
			return new ChatApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

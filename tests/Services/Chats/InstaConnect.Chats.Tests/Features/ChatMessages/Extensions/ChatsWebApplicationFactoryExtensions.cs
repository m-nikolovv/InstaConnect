using InstaConnect.Chats.Presentation.Features.ChatMessages.Utilities;
using InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Tests.Features.ChatMessages.Helpers;
using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;

namespace InstaConnect.Chats.Tests.Features.ChatMessages.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatMessageEventClient CreateMessageEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new ChatMessageEventClient(eventClient);
		}

		public IChatMessageNotificationClient CreateMessageNotificationClient(UserId participantTwoId)
		{
			var connection = webApplicationFactory.CreateHubConnection(participantTwoId.Id, ChatMessageRoutes.Hub);

			return new ChatMessageNotificationClient(new NotificationClient(connection));
		}
	}
}

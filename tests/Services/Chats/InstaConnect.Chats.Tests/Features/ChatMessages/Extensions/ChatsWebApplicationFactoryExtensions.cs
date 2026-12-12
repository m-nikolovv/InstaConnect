using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Options;
using InstaConnect.Chats.Tests.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Tests.Features.ChatMessages.Helpers;
using InstaConnect.Common.Tests.Features.Extensions;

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
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<ChatMessageHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(participantTwoId.Id, hubRoute.TrimLeadingSlash());

			return new ChatMessageNotificationClient(connection);
		}
	}
}

using InstaConnect.Chats.Presentation.Features.Chats.Models.Options;
using InstaConnect.Chats.Tests.Features.Chats.Abstractions;
using InstaConnect.Chats.Tests.Features.Chats.Helpers;
using InstaConnect.Common.Tests.Features.Extensions;

namespace InstaConnect.Chats.Tests.Features.Chats.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new ChatEventClient(eventClient);
		}

		public IChatNotificationClient CreateNotificationClient(UserId participantTwoId)
		{
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<ChatHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(participantTwoId.Id, hubRoute.TrimLeadingSlash());

			return new ChatNotificationClient(connection);
		}
	}
}

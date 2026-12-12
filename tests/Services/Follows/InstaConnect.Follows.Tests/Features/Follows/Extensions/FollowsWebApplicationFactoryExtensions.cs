using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Common.Tests.Features.Helpers;
using InstaConnect.Follows.Presentation.Features.Follows.Utilities;
using InstaConnect.Follows.Tests.Features.Common.Utilities;
using InstaConnect.Follows.Tests.Features.Follows.Abstractions;
using InstaConnect.Follows.Tests.Features.Follows.Helpers;

namespace InstaConnect.Follows.Tests.Features.Follows.Extensions;

public static class FollowsWebApplicationFactoryExtensions
{
	extension(FollowsWebApplicationFactory webApplicationFactory)
	{
		public IFollowNotificationClient CreateNotificationClient(UserId followingId)
		{
			var connection = webApplicationFactory.CreateHubConnection(followingId.Id, FollowRoutes.Hub);

			return new FollowNotificationClient(new NotificationClient(connection));
		}

		public IFollowEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new FollowEventClient(eventClient);
		}
	}
}

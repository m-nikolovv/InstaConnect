using InstaConnect.Common.Tests.Features.Extensions;
using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;
using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Helpers;

namespace InstaConnect.Identity.Tests.Features.UserClaims.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserClaimEventClient CreateClaimEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserClaimEventClient(eventClient);
		}

		public IUserClaimNotificationClient CreateClaimNotificationClient(UserId userId)
		{
			var hubRoute = webApplicationFactory.Services
				.GetRequiredService<UserClaimHubOptions>()
				.HubRoute;

			var connection = webApplicationFactory.CreateHubConnection(userId.Id, hubRoute.TrimLeadingSlash());

			return new UserClaimNotificationClient(connection);
		}
	}
}

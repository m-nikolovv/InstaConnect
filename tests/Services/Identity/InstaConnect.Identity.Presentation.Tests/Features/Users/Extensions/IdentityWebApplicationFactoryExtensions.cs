using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Identity.Presentation.Tests.Features.Users.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Features.Users.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserApiClient CreateApiClient()
		{
			return new UserApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

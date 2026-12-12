using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Extensions;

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

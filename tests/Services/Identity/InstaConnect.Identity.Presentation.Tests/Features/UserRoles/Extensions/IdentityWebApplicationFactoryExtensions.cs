using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserRoleApiClient CreateRoleApiClient()
		{
			return new UserRoleApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

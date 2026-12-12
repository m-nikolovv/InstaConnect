using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Abstractions;
using InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Helpers;

namespace InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Extensions;

public static class FollowsWebApplicationFactoryExtensions
{
	extension(FollowsWebApplicationFactory webApplicationFactory)
	{
		public IFollowApiClient CreateApiClient()
		{
			return new FollowApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

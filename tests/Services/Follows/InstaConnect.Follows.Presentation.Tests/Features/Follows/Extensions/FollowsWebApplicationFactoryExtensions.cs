using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Follows.Presentation.Tests.Features.Follows.Abstractions;
using InstaConnect.Follows.Presentation.Tests.Features.Follows.Helpers;
using InstaConnect.Follows.Tests.Features.Common.Utilities;

namespace InstaConnect.Follows.Presentation.Tests.Features.Follows.Extensions;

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

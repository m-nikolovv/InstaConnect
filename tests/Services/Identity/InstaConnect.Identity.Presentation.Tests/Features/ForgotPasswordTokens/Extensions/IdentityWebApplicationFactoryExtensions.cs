using InstaConnect.Common.Presentation.Tests.Features.Helpers;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.ForgotPasswordTokens.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.ForgotPasswordTokens.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.ForgotPasswordTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IForgotPasswordTokenApiClient CreateForgotPasswordTokenApiClient()
		{
			return new ForgotPasswordTokenApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}

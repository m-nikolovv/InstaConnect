using InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Helpers;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IEmailConfirmationTokenApiClient CreateEmailConfirmationTokenApiClient()
		{
			return new EmailConfirmationTokenApiClient(webApplicationFactory.CreateClient());
		}
	}
}

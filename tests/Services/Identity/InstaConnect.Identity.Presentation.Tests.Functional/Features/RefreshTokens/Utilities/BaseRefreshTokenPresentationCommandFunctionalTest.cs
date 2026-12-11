using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenPresentationCommandFunctionalTest : BaseRefreshTokenWebCommandTest
{
	protected IRefreshTokenApiClient RefreshTokenApiClient { get; }

	protected BaseRefreshTokenPresentationCommandFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		RefreshTokenApiClient = webApplicationFactory.CreateRefreshTokenApiClient();
	}
}

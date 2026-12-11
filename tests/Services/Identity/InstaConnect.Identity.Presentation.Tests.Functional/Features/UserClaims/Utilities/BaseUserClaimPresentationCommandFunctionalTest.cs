using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserClaims.Extensions;
using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserClaims.Utilities;

public abstract class BaseUserClaimPresentationCommandFunctionalTest : BaseUserClaimWebCommandTest
{
	protected IUserClaimApiClient ClaimApiClient { get; }

	protected IUserClaimEventClient ClaimEventClient { get; }

	protected IUserClaimNotificationClient ClaimNotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseUserClaimPresentationCommandFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ClaimApiClient = webApplicationFactory.CreateClaimApiClient();
		ClaimEventClient = webApplicationFactory.CreateClaimEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		ClaimNotificationClient = webApplicationFactory.CreateClaimNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await ClaimEventClient.StartAsync(CancellationToken);
		await ClaimNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await ClaimEventClient.StopAsync(CancellationToken);
		await ClaimNotificationClient.StopAsync(CancellationToken);
	}
}

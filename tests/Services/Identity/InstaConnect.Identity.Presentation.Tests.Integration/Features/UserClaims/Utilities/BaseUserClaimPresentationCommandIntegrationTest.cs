using InstaConnect.Identity.Presentation.Features.UserClaims.Controllers.v1;
using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Integration.Features.UserClaims.Utilities;

public abstract class BaseUserClaimPresentationCommandIntegrationTest : BaseUserClaimWebCommandTest
{
	protected UserClaimCommandController Controller { get; }

	protected IUserClaimEventClient ClaimEventClient { get; }

	protected IUserClaimNotificationClient ClaimNotificationClient { get; }

	protected BaseUserClaimPresentationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetUserClaimCommandController();
		ClaimEventClient = webApplicationFactory.CreateClaimEventClient();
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

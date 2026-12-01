using InstaConnect.Identity.Domain.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Domain.Tests.Features.UserClaims.Utilities;
using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Extensions;

namespace InstaConnect.Identity.Domain.Tests.Integration.Features.UserClaims.Utilities;

public abstract class BaseUserClaimDomainCommandIntegrationTest : BaseUserClaimWebCommandTest
{
	protected IUserClaimCommandService Service { get; }

	protected IUserClaimEventClient ClaimEventClient { get; }

	protected IUserClaimNotificationClient ClaimNotificationClient { get; }

	protected BaseUserClaimDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetClaimCommandService();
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

using InstaConnect.Identity.Tests.Features.UserClaims.Abstractions;
using InstaConnect.Identity.Tests.Features.UserClaims.Extensions;

namespace InstaConnect.Identity.Application.Tests.Integration.Features.UserClaims.Utilities;

public abstract class BaseUserClaimApplicationCommandIntegrationTest : BaseUserClaimWebCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IUserClaimEventClient ClaimEventClient { get; }

	protected IUserClaimNotificationClient ClaimNotificationClient { get; }

	protected BaseUserClaimApplicationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Sender = ServiceScope.GetSender();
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

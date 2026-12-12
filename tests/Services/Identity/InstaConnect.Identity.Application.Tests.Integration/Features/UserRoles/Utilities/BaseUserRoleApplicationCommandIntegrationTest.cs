using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Application.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationCommandIntegrationTest : BaseUserRoleWebCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IUserRoleEventClient RoleEventClient { get; }

	protected IUserRoleNotificationClient RoleNotificationClient { get; }

	protected BaseUserRoleApplicationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Sender = ServiceScope.GetSender();
		RoleEventClient = webApplicationFactory.CreateRoleEventClient();
		RoleNotificationClient = webApplicationFactory.CreateRoleNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await RoleEventClient.StartAsync(CancellationToken);
		await RoleNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await RoleEventClient.StopAsync(CancellationToken);
		await RoleNotificationClient.StopAsync(CancellationToken);
	}
}

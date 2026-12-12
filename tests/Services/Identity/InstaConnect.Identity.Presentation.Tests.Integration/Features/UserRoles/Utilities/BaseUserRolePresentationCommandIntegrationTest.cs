using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationCommandIntegrationTest : BaseUserRoleWebCommandTest
{
	protected UserRoleCommandController Controller { get; }

	protected IUserRoleEventClient RoleEventClient { get; }

	protected IUserRoleNotificationClient RoleNotificationClient { get; }

	protected BaseUserRolePresentationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetUserRoleCommandController();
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

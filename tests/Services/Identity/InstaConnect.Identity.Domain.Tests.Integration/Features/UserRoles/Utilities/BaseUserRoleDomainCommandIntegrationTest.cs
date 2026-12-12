using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleDomainCommandIntegrationTest : BaseUserRoleWebCommandTest
{
	protected IUserRoleCommandService Service { get; }

	protected IUserRoleEventClient RoleEventClient { get; }

	protected IUserRoleNotificationClient RoleNotificationClient { get; }

	protected BaseUserRoleDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetRoleCommandService();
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

using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Extensions;
using InstaConnect.Identity.Tests.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Tests.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationCommandFunctionalTest : BaseUserRoleWebCommandTest
{
	protected IUserRoleApiClient RoleApiClient { get; }

	protected IUserRoleEventClient RoleEventClient { get; }

	protected IUserRoleNotificationClient RoleNotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseUserRolePresentationCommandFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		RoleApiClient = webApplicationFactory.CreateRoleApiClient();
		RoleEventClient = webApplicationFactory.CreateRoleEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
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

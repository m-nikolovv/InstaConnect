using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationQueryFunctionalTest : BaseUserRoleWebQueryTest
{
	protected IUserRoleApiClient RoleApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseUserRolePresentationQueryFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		RoleApiClient = webApplicationFactory.CreateRoleApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}

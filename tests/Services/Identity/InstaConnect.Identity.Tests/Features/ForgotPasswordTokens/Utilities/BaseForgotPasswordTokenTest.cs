using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenTest : BaseIdentityTest
{
	protected ICollection<UserRole> UserUserRoles { get; }
	protected UserRoleIdRangeBuilderFactory UserUserRoleIdRangeBuilderFactory { get; }
	protected UserRoleIdRangeBuilder UserUserRoleIdRangeBuilder { get; }
	protected ICollection<UserRoleId> UserUserRoleIds { get; }
	protected ICollection<UserRoleResponse> UserUserRoleResponses { get; }

	protected BaseForgotPasswordTokenTest(IPasswordHasher passwordHasher, bool isEmailConfirmed = true) : base(passwordHasher, isEmailConfirmed)
	{
		UserUserRoles = [.. User.UserRoles];
		UserUserRoleIdRangeBuilderFactory = new();
		UserUserRoleIdRangeBuilder = UserUserRoleIdRangeBuilderFactory.Create([.. UserUserRoles.Select(u => u.Id)]);
		UserUserRoleIds = UserUserRoleIdRangeBuilder.Build();
		UserUserRoleResponses = UserUserRoles.ToFullResponse();
	}
}

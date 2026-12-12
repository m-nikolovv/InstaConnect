using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Builders;
using InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Builders;
using InstaConnect.Identity.Tests.Features.RefreshTokens.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseIdentityTest
{
	protected ICollection<UserRole> UserUserRoles { get; }
	protected UserRoleIdRangeBuilderFactory UserUserRoleIdRangeBuilderFactory { get; }
	protected UserRoleIdRangeBuilder UserUserRoleIdRangeBuilder { get; }
	protected ICollection<UserRoleId> UserUserRoleIds { get; }
	protected ICollection<UserRoleResponse> UserUserRoleResponses { get; }

	protected ICollection<RefreshToken> UserRefreshTokens { get; }
	protected RefreshTokenIdRangeBuilderFactory UserRefreshTokenIdRangeBuilderFactory { get; }
	protected RefreshTokenIdRangeBuilder UserRefreshTokenIdRangeBuilder { get; }
	protected ICollection<RefreshTokenId> UserRefreshTokenIds { get; }

	protected ICollection<ForgotPasswordToken> UserForgotPasswordTokens { get; }
	protected ForgotPasswordTokenIdRangeBuilderFactory UserForgotPasswordTokenIdRangeBuilderFactory { get; }
	protected ForgotPasswordTokenIdRangeBuilder UserForgotPasswordTokenIdRangeBuilder { get; }
	protected ICollection<ForgotPasswordTokenId> UserForgotPasswordTokenIds { get; }

	protected ICollection<EmailConfirmationToken> UserEmailConfirmationTokens { get; }
	protected EmailConfirmationTokenIdRangeBuilderFactory UserEmailConfirmationTokenIdRangeBuilderFactory { get; }
	protected EmailConfirmationTokenIdRangeBuilder UserEmailConfirmationTokenIdRangeBuilder { get; }
	protected ICollection<EmailConfirmationTokenId> UserEmailConfirmationTokenIds { get; }

	protected BaseUserTest(IPasswordHasher passwordHasher, bool isEmailConfirmed = true) : base(passwordHasher, isEmailConfirmed)
	{
		UserUserRoles = [.. User.UserRoles];
		UserUserRoleIdRangeBuilderFactory = new();
		UserUserRoleIdRangeBuilder = UserUserRoleIdRangeBuilderFactory.Create([.. UserUserRoles.Select(u => u.Id)]);
		UserUserRoleIds = UserUserRoleIdRangeBuilder.Build();
		UserUserRoleResponses = UserUserRoles.ToFullResponse();

		UserRefreshTokens = [.. User.RefreshTokens];
		UserRefreshTokenIdRangeBuilderFactory = new();
		UserRefreshTokenIdRangeBuilder = UserRefreshTokenIdRangeBuilderFactory.Create([.. UserRefreshTokens.Select(r => r.Id)]);
		UserRefreshTokenIds = UserRefreshTokenIdRangeBuilder.Build();

		UserForgotPasswordTokens = [.. User.ForgotPasswordTokens];
		UserForgotPasswordTokenIdRangeBuilderFactory = new();
		UserForgotPasswordTokenIdRangeBuilder = UserForgotPasswordTokenIdRangeBuilderFactory.Create([.. UserForgotPasswordTokens.Select(f => f.Id)]);
		UserForgotPasswordTokenIds = UserForgotPasswordTokenIdRangeBuilder.Build();

		UserEmailConfirmationTokens = [.. User.EmailConfirmationTokens];
		UserEmailConfirmationTokenIdRangeBuilderFactory = new();
		UserEmailConfirmationTokenIdRangeBuilder = UserEmailConfirmationTokenIdRangeBuilderFactory.Create([.. UserEmailConfirmationTokens.Select(e => e.Id)]);
		UserEmailConfirmationTokenIds = UserEmailConfirmationTokenIdRangeBuilder.Build();
	}
}

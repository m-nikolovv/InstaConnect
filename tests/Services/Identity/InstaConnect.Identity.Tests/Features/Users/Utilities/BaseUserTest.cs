using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Builders;
using InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Builders;
using InstaConnect.Identity.Tests.Features.RefreshTokens.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseTest
{
	protected IPasswordHasher PasswordHasher { get; }
	protected string Password { get; }

	protected UserBuilderFactory UserBuilderFactory { get; }
	protected UserBuilder UserBuilder { get; }
	protected User User { get; }
	protected ICollection<User> Users { get; }

	protected UserIdBuilderFactory UserIdBuilderFactory { get; }
	protected UserIdBuilder UserIdBuilder { get; }
	protected UserId UserId { get; }

	protected UserIdRangeBuilderFactory UserIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder UserIdRangeBuilder { get; }
	protected ICollection<UserId> UserIds { get; }

	protected UserRoleBuilderFactory UserRoleBuilderFactory { get; }
	protected UserRoleBuilder UserRoleBuilder { get; }
	protected UserRole UserRole { get; }
	protected ICollection<UserRole> UserRoles { get; }

	protected UserRoleIdBuilderFactory UserRoleIdBuilderFactory { get; }
	protected UserRoleIdBuilder UserRoleIdBuilder { get; }
	protected UserRoleId UserRoleId { get; }

	protected UserRoleIdRangeBuilderFactory UserRoleIdRangeBuilderFactory { get; }
	protected UserRoleIdRangeBuilder UserRoleIdRangeBuilder { get; }
	protected ICollection<UserRoleId> UserRoleIds { get; }

	protected RefreshTokenBuilderFactory RefreshTokenBuilderFactory { get; }
	protected RefreshTokenBuilder RefreshTokenBuilder { get; }
	protected RefreshToken RefreshToken { get; }
	protected ICollection<RefreshToken> RefreshTokens { get; }

	protected RefreshTokenIdBuilderFactory RefreshTokenIdBuilderFactory { get; }
	protected RefreshTokenIdBuilder RefreshTokenIdBuilder { get; }
	protected RefreshTokenId RefreshTokenId { get; }

	protected RefreshTokenIdRangeBuilderFactory RefreshTokenIdRangeBuilderFactory { get; }
	protected RefreshTokenIdRangeBuilder RefreshTokenIdRangeBuilder { get; }
	protected ICollection<RefreshTokenId> RefreshTokenIds { get; }

	protected ForgotPasswordTokenBuilderFactory ForgotPasswordTokenBuilderFactory { get; }
	protected ForgotPasswordTokenBuilder ForgotPasswordTokenBuilder { get; }
	protected ForgotPasswordToken ForgotPasswordToken { get; }
	protected ICollection<ForgotPasswordToken> ForgotPasswordTokens { get; }

	protected ForgotPasswordTokenIdBuilderFactory ForgotPasswordTokenIdBuilderFactory { get; }
	protected ForgotPasswordTokenIdBuilder ForgotPasswordTokenIdBuilder { get; }
	protected ForgotPasswordTokenId ForgotPasswordTokenId { get; }

	protected ForgotPasswordTokenIdRangeBuilderFactory ForgotPasswordTokenIdRangeBuilderFactory { get; }
	protected ForgotPasswordTokenIdRangeBuilder ForgotPasswordTokenIdRangeBuilder { get; }
	protected ICollection<ForgotPasswordTokenId> ForgotPasswordTokenIds { get; }

	protected EmailConfirmationTokenBuilderFactory EmailConfirmationTokenBuilderFactory { get; }
	protected EmailConfirmationTokenBuilder EmailConfirmationTokenBuilder { get; }
	protected EmailConfirmationToken EmailConfirmationToken { get; }
	protected ICollection<EmailConfirmationToken> EmailConfirmationTokens { get; }

	protected EmailConfirmationTokenIdBuilderFactory EmailConfirmationTokenIdBuilderFactory { get; }
	protected EmailConfirmationTokenIdBuilder EmailConfirmationTokenIdBuilder { get; }
	protected EmailConfirmationTokenId EmailConfirmationTokenId { get; }

	protected EmailConfirmationTokenIdRangeBuilderFactory EmailConfirmationTokenIdRangeBuilderFactory { get; }
	protected EmailConfirmationTokenIdRangeBuilder EmailConfirmationTokenIdRangeBuilder { get; }
	protected ICollection<EmailConfirmationTokenId> EmailConfirmationTokenIds { get; }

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

	protected BaseUserTest(IPasswordHasher passwordHasher)
	{
		PasswordHasher = passwordHasher;
		Password = UserDataFaker.GetPassword();

		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create(PasswordHasher.Hash(Password));
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		UserIdRangeBuilderFactory = new();
		UserIdRangeBuilder = UserIdRangeBuilderFactory.Create(Users.Ids);
		UserIds = UserIdRangeBuilder.Build();

		UserRoleBuilderFactory = new();
		UserRoleBuilder = UserRoleBuilderFactory.Create(User);
		UserRole = UserRoleBuilder.BuildAttached();
		UserRoles = UserRole.GenerateAttached(Users);

		UserRoleIdBuilderFactory = new();
		UserRoleIdBuilder = UserRoleIdBuilderFactory.Create(UserRole.Id);
		UserRoleId = UserRoleIdBuilder.Build();

		UserRoleIdRangeBuilderFactory = new();
		UserRoleIdRangeBuilder = UserRoleIdRangeBuilderFactory.Create(UserRoles.Ids);
		UserRoleIds = UserRoleIdRangeBuilder.Build();

		RefreshTokenBuilderFactory = new();
		RefreshTokenBuilder = RefreshTokenBuilderFactory.Create(User);
		RefreshToken = RefreshTokenBuilder.BuildAttached();
		RefreshTokens = RefreshToken.GenerateAttached(Users);

		RefreshTokenIdBuilderFactory = new();
		RefreshTokenIdBuilder = RefreshTokenIdBuilderFactory.Create(RefreshToken.Id);
		RefreshTokenId = RefreshTokenIdBuilder.Build();

		RefreshTokenIdRangeBuilderFactory = new();
		RefreshTokenIdRangeBuilder = RefreshTokenIdRangeBuilderFactory.Create(RefreshTokens.Ids);
		RefreshTokenIds = RefreshTokenIdRangeBuilder.Build();

		ForgotPasswordTokenBuilderFactory = new();
		ForgotPasswordTokenBuilder = ForgotPasswordTokenBuilderFactory.Create(User);
		ForgotPasswordToken = ForgotPasswordTokenBuilder.BuildAttached();
		ForgotPasswordTokens = ForgotPasswordToken.GenerateAttached(Users);

		ForgotPasswordTokenIdBuilderFactory = new();
		ForgotPasswordTokenIdBuilder = ForgotPasswordTokenIdBuilderFactory.Create(ForgotPasswordToken.Id);
		ForgotPasswordTokenId = ForgotPasswordTokenIdBuilder.Build();

		ForgotPasswordTokenIdRangeBuilderFactory = new();
		ForgotPasswordTokenIdRangeBuilder = ForgotPasswordTokenIdRangeBuilderFactory.Create(ForgotPasswordTokens.Ids);
		ForgotPasswordTokenIds = ForgotPasswordTokenIdRangeBuilder.Build();

		EmailConfirmationTokenBuilderFactory = new();
		EmailConfirmationTokenBuilder = EmailConfirmationTokenBuilderFactory.Create(User);
		EmailConfirmationToken = EmailConfirmationTokenBuilder.BuildAttached();
		EmailConfirmationTokens = EmailConfirmationToken.GenerateAttached(Users);

		EmailConfirmationTokenIdBuilderFactory = new();
		EmailConfirmationTokenIdBuilder = EmailConfirmationTokenIdBuilderFactory.Create(EmailConfirmationToken.Id);
		EmailConfirmationTokenId = EmailConfirmationTokenIdBuilder.Build();

		EmailConfirmationTokenIdRangeBuilderFactory = new();
		EmailConfirmationTokenIdRangeBuilder = EmailConfirmationTokenIdRangeBuilderFactory.Create(EmailConfirmationTokens.Ids);
		EmailConfirmationTokenIds = EmailConfirmationTokenIdRangeBuilder.Build();

		UserUserRoles = [.. User.UserRoles];
		UserUserRoleIdRangeBuilderFactory = new();
		UserUserRoleIdRangeBuilder = UserUserRoleIdRangeBuilderFactory.Create(UserUserRoles.Ids);
		UserUserRoleIds = UserUserRoleIdRangeBuilder.Build();
		UserUserRoleResponses = UserUserRoles.ToFullResponse();

		UserRefreshTokens = [.. User.RefreshTokens];
		UserRefreshTokenIdRangeBuilderFactory = new();
		UserRefreshTokenIdRangeBuilder = UserRefreshTokenIdRangeBuilderFactory.Create(UserRefreshTokens.Ids);
		UserRefreshTokenIds = UserRefreshTokenIdRangeBuilder.Build();

		UserForgotPasswordTokens = [.. User.ForgotPasswordTokens];
		UserForgotPasswordTokenIdRangeBuilderFactory = new();
		UserForgotPasswordTokenIdRangeBuilder = UserForgotPasswordTokenIdRangeBuilderFactory.Create(UserForgotPasswordTokens.Ids);
		UserForgotPasswordTokenIds = UserForgotPasswordTokenIdRangeBuilder.Build();

		UserEmailConfirmationTokens = [.. User.EmailConfirmationTokens];
		UserEmailConfirmationTokenIdRangeBuilderFactory = new();
		UserEmailConfirmationTokenIdRangeBuilder = UserEmailConfirmationTokenIdRangeBuilderFactory.Create(UserEmailConfirmationTokens.Ids);
		UserEmailConfirmationTokenIds = UserEmailConfirmationTokenIdRangeBuilder.Build();
	}
}

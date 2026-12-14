using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Builders;
using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenTest : BaseTest
{
	protected IPasswordHasher PasswordHasher { get; }
	protected string Password { get; }

	protected DateTimeOffset EmailConfirmationTokenExpiredDate { get; }
	protected DateTimeOffset EmailConfirmationTokenUnexpiredDate { get; }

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

	protected BaseEmailConfirmationTokenTest(IPasswordHasher passwordHasher)
	{
		PasswordHasher = passwordHasher;
		Password = UserDataFaker.GetPassword();

		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create(PasswordHasher.Hash(Password));
		User = UserBuilder.WithUnconfirmedEmail().Build();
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

		EmailConfirmationTokenExpiredDate = EmailConfirmationTokenDataFaker.GetExpired(EmailConfirmationToken.ExpiresAtUtc);
		EmailConfirmationTokenUnexpiredDate = EmailConfirmationTokenDataFaker.GetUnexpired(EmailConfirmationToken.ExpiresAtUtc);

		UserUserRoles = [.. User.UserRoles];
		UserUserRoleIdRangeBuilderFactory = new();
		UserUserRoleIdRangeBuilder = UserUserRoleIdRangeBuilderFactory.Create(UserUserRoles.Ids);
		UserUserRoleIds = UserUserRoleIdRangeBuilder.Build();
		UserUserRoleResponses = UserUserRoles.ToFullResponse();
	}
}

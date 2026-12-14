using InstaConnect.Identity.Tests.Features.RefreshTokens.Builders;

namespace InstaConnect.Identity.Tests.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenTest : BaseTest
{
	protected IPasswordHasher PasswordHasher { get; }
	protected string Password { get; }
	protected string NewPassword { get; }

	protected DateTimeOffset RefreshTokenExpiredDate { get; }
	protected DateTimeOffset RefreshTokenUnexpiredDate { get; }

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

	protected BaseRefreshTokenTest(IPasswordHasher passwordHasher)
	{
		PasswordHasher = passwordHasher;
		Password = UserDataFaker.GetPassword();
		NewPassword = UserDataFaker.GetPassword();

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

		RefreshTokenExpiredDate = RefreshTokenDataFaker.GetExpired(RefreshToken.ExpiresAtUtc);
		RefreshTokenUnexpiredDate = RefreshTokenDataFaker.GetUnexpired(RefreshToken.ExpiresAtUtc);
	}
}

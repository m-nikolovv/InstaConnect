using InstaConnect.Identity.Tests.Features.UserRoles.Builders;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleTest : BaseTest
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

	protected BaseUserRoleTest(IPasswordHasher passwordHasher)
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

		UserRoleBuilderFactory = new();
		UserRoleBuilder = UserRoleBuilderFactory.Create(User);
		UserRole = UserRoleBuilder.BuildAttached();
		UserRoles = UserRole.GenerateAttached(Users);

		UserRoleIdBuilderFactory = new();
		UserRoleIdBuilder = UserRoleIdBuilderFactory.Create(UserRole.Id);
		UserRoleId = UserRoleIdBuilder.Build();

		UserRoleIdRangeBuilderFactory = new();
		UserRoleIdRangeBuilder = UserRoleIdRangeBuilderFactory.Create([.. UserRoles.Select(u => u.Id)]);
		UserRoleIds = UserRoleIdRangeBuilder.Build();
	}
}

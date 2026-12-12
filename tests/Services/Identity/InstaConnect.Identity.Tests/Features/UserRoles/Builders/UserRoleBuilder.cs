namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleBuilder
{
	private string _id;
	private readonly User _user;
	private readonly Role _role;
	private readonly DateTimeOffset _createdAtUtc;

	public UserRoleBuilder(User user)
	{
		_id = user.Id.Id;
		_user = user;
		_role = UserRoleDataFaker.GetRole();
		_createdAtUtc = UserRoleDataFaker.GetCreatedAtUtc();
	}

	public UserRoleBuilder(UserRole userRole)
	{
		_id = userRole.Id.Id.Id;
		_user = userRole.User!;
		_role = userRole.Id.Role;
		_createdAtUtc = userRole.CreatedAtUtc;
	}

	public UserRoleBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public UserRole BuildAttached()
	{
		var userRole = Build();

		_user.AddUserRole(userRole);

		return userRole;
	}

	public UserRole Build()
	{
		var userRole = new UserRole(
			new(
				new(_id),
				_role),
			_createdAtUtc);

		userRole.AddUser(_user);

		return userRole;
	}
}

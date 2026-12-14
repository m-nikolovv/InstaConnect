namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleIdBuilder
{
	private string _id;
	private readonly Role _role;

	public UserRoleIdBuilder(UserRoleId id)
	{
		_id = id.Id.Id;
		_role = id.Role;
	}

	public UserRoleIdBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public UserRoleId Build()
	{
		return new(new(_id), _role);
	}
}

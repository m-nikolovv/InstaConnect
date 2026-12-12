namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class AddUserRoleApiRequestBuilder
{
	private string _id;
	private Role _role;

	public AddUserRoleApiRequestBuilder(User user)
	{
		_id = user.Id.Id;
		_role = UserRoleDataFaker.GetRole();
	}

	public AddUserRoleApiRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public AddUserRoleApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public AddUserRoleApiRequestBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public AddUserRoleApiRequest Build()
	{
		return new(_id, new(_role));
	}
}

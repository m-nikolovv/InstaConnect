namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleApiRequestBuilder
{
	private string _id;
	private Role _role;

	public DeleteUserRoleApiRequestBuilder(UserRole userRole)
	{
		_id = userRole.Id.Id.Id;
		_role = userRole.Id.Role;
	}

	public DeleteUserRoleApiRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeleteUserRoleApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeleteUserRoleApiRequestBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public DeleteUserRoleApiRequest Build()
	{
		return new(_id, _role);
	}
}

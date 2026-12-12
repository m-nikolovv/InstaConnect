using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class AddUserRoleCommandRequestBuilder
{
	private string _id;
	private Role _role;

	public AddUserRoleCommandRequestBuilder(User user)
	{
		_id = user.Id.Id;
		_role = UserRoleDataFaker.GetRole();
	}

	public AddUserRoleCommandRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public AddUserRoleCommandRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public AddUserRoleCommandRequestBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public AddUserRoleCommandRequest Build()
	{
		return new(_id, _role);
	}
}

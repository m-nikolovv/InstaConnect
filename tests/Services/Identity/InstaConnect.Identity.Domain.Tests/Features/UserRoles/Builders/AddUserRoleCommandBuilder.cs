using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class AddUserRoleCommandBuilder
{
	private string _id;
	private Role _role;

	public AddUserRoleCommandBuilder(User user)
	{
		_id = user.Id.Id;
		_role = UserRoleDataFaker.GetRole();
	}

	public AddUserRoleCommandBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public AddUserRoleCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public AddUserRoleCommandBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public AddUserRoleCommand Build()
	{
		return new(
			new(_id),
			_role);
	}
}

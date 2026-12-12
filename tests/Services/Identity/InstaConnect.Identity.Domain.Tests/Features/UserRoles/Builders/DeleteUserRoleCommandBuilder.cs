using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleCommandBuilder
{
	private string _id;
	private Role _role;

	public DeleteUserRoleCommandBuilder(UserRole userRole)
	{
		_id = userRole.Id.Id.Id;
		_role = userRole.Id.Role;
	}

	public DeleteUserRoleCommandBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeleteUserRoleCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeleteUserRoleCommandBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public DeleteUserRoleCommand Build()
	{
		return new(
			new(
				new(_id),
				_role));
	}
}

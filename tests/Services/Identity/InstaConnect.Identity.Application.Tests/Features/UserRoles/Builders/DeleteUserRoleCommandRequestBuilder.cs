using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class DeleteUserRoleCommandRequestBuilder
{
	private string _id;
	private Role _role;

	public DeleteUserRoleCommandRequestBuilder(UserRole userRole)
	{
		_id = userRole.Id.Id.Id;
		_role = userRole.Id.Role;
	}

	public DeleteUserRoleCommandRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeleteUserRoleCommandRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeleteUserRoleCommandRequestBuilder WithRole(IEnumTransformer<Role> transformer)
	{
		_role = transformer.Transform(_role);

		return this;
	}

	public DeleteUserRoleCommandRequest Build()
	{
		return new(_id, _role);
	}
}

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Builders;

public class UserRolesFilterQueryBuilder
{
	private string _id;

	public UserRolesFilterQueryBuilder(UserRole userRole)
	{
		_id = userRole.Id.Id.Id;
	}

	public UserRolesFilterQueryBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public UserRolesFilterQuery Build()
	{
		return new(new(_id));
	}
}

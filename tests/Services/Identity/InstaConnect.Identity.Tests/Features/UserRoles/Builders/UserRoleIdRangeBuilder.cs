namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleIdRangeBuilder
{
	private readonly ICollection<UserRoleIdBuilder> _idBuilders;

	public UserRoleIdRangeBuilder(ICollection<UserRoleIdBuilder> idBuilders)
	{
		_idBuilders = idBuilders;
	}

	public UserRoleIdRangeBuilder WithId(IStringTransformer transformer)
	{
		foreach (var idBuilder in _idBuilders)
		{
			idBuilder.WithId(transformer);
		}

		return this;
	}

	public ICollection<UserRoleId> Build()
	{
		return [.. _idBuilders.Select(idBuilder => idBuilder.Build())];
	}
}

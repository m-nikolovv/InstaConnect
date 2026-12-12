namespace InstaConnect.Identity.Tests.Features.UserRoles.Builders;

public class UserRoleIdRangeBuilderFactory
{
	private readonly UserRoleIdBuilderFactory _idBuilderFactory;

	public UserRoleIdRangeBuilderFactory()
	{
		_idBuilderFactory = new();
	}

	public UserRoleIdRangeBuilder Create(ICollection<UserRoleId> ids)
	{
		return new([.. ids.Select(_idBuilderFactory.Create)]);
	}
}

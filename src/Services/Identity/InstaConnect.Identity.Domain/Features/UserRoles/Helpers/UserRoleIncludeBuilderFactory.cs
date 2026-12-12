namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

public class UserRoleIncludeBuilderFactory : IUserRoleIncludeBuilderFactory
{
	private readonly IUserRoleIncludeDescriptorFactory _descriptorFactory;

	public UserRoleIncludeBuilderFactory(IUserRoleIncludeDescriptorFactory descriptorFactory)
	{
		_descriptorFactory = descriptorFactory;
	}

	public UserRoleIncludeBuilder Create()
	{
		return new UserRoleIncludeBuilder([], _descriptorFactory);
	}
}

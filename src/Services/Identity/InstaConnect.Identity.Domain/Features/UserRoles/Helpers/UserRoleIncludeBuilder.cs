namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

public class UserRoleIncludeBuilder
{
	private readonly ICollection<IdentityIncludeDescriptor> _descriptors;
	private readonly IUserRoleIncludeDescriptorFactory _descriptorsFactory;

	public UserRoleIncludeBuilder(
		ICollection<IdentityIncludeDescriptor> descriptors,
		IUserRoleIncludeDescriptorFactory descriptorsFactory)
	{
		_descriptors = descriptors;
		_descriptorsFactory = descriptorsFactory;
	}
	public UserRoleIncludeBuilder WithUser()
	{
		_descriptors.Add(_descriptorsFactory.CreateUser());

		return this;
	}

	public UserRoleIncludeBuilder WithUser(UserInclude include)
	{
		_descriptors.Add(_descriptorsFactory.CreateUser());
		_descriptors.AddRange(include.Descriptors);

		return this;
	}

	public UserRoleInclude Build()
	{
		return new(_descriptors);
	}
}

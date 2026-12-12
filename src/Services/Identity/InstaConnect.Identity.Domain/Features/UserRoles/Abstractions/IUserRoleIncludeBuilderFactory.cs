using InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleIncludeBuilderFactory
{
	public UserRoleIncludeBuilder Create();
}

using InstaConnect.Common.Infrastructure.Features.Events.Utilities;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

public static class UserRoleEventRequestExtensions
{
	extension(UserRoleEventRequest userRole)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(userRole.Id, userRole.Role);
		}
	}
}

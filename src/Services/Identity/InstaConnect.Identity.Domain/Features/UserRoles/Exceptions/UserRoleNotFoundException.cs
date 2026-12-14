using InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRoleNotFoundException : NotFoundException
{
	public UserRoleNotFoundException(UserRoleId id)
		: base(UserRoleExceptionErrorMessages.GetNotFoundMessage(id))
	{
	}
}

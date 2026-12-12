using InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRoleAlreadyExistsException : BadRequestException
{
	public UserRoleAlreadyExistsException(UserRoleId id)
		: base(UserRoleExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}
}

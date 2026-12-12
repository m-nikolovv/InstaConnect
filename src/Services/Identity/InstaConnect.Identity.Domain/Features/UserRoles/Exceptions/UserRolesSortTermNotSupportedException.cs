using InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRolesSortTermNotSupportedException : BadRequestException
{
	public UserRolesSortTermNotSupportedException(UserRolesSortTerm sortTerm)
		: base(UserRoleExceptionErrorMessages.GetSortTermNotSupportedMessage(sortTerm))
	{
	}

	public UserRolesSortTermNotSupportedException(UserRolesSortTerm sortTerm, Exception exception)
		: base(UserRoleExceptionErrorMessages.GetSortTermNotSupportedMessage(sortTerm), exception)
	{
	}
}

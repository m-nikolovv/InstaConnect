using InstaConnect.Common.Application.Tests.Features.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockSetups
{
	extension(IApplicationSender sender)
	{
		public void SetupSendAsync(
		GetAllUserRolesApiRequest request,
		User user,
		ICollection<UserRole> userRoles,
		CancellationToken cancellationToken)
		{
			sender.SetupSendAsync(request.IsGetAllUserRolesQueryRequest(), userRoles.ToResponse(request, user), cancellationToken);
		}

		public void SetupSendAsync(
			AddUserRoleApiRequest request,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			sender.SetupSendAsync(request.IsAddUserRoleCommandRequest(), userRole.ToResponse(request), cancellationToken);
		}
	}
}

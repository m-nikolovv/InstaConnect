using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockSetups
{
	extension(IUserRoleQueryService service)
	{
		public void SetupGetAllAsync(
		GetAllUserRolesQueryRequest request,
		User user,
		ICollection<UserRole> userRoles,
		CancellationToken cancellationToken)
		{
			service.SetupGetAllAsync(request.IsGetAllUserRolesQuery(), userRoles.ToResponse(request, user), cancellationToken);
		}

		public void SetupGetAllAsync(
			GetAllUserRolesQuery query,
			UserRoleCollectionResponse response,
			CancellationToken cancellationToken)
		{
			service
				.GetAllAsync(query, cancellationToken)
				.ReturnsTaskResponse(response);
		}
	}

	extension(IUserRoleCommandService service)
	{
		public void SetupAddAsync(
		AddUserRoleCommandRequest request,
		UserRole userRole,
		CancellationToken cancellationToken)
		{
			service.SetupAddAsync(request.IsAddUserRoleCommand(), userRole.ToResponse(request), cancellationToken);
		}

		public void SetupAddAsync(
			AddUserRoleCommand command,
			UserRoleId id,
			CancellationToken cancellationToken)
		{
			service
				.AddAsync(command, cancellationToken)
				.ReturnsTaskResponse(id);
		}
	}
}

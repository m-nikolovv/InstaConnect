using InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Assertions;

public static class UserRoleMatchAssertions
{
	extension(AddUserRoleCommandResponse response)
	{
		public void ShouldSatisfy(AddUserRoleCommandRequest request, UserRole userRole)
		{
			response.ShouldSatisfy(p => p.Matches(request, userRole));
		}
	}

	extension(GetAllUserRolesQueryResponse response)
	{
		public void ShouldSatisfy(
			GetAllUserRolesQueryRequest request,
			User user,
			ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(request, user, userRoles));
		}

		public void ShouldSatisfy(
			GetAllUserRolesQueryRequest request,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(request, user, userRoles, termTransformer));
		}
	}

	extension(UserRole userRole)
	{
		public void ShouldSatisfy(AddUserRoleCommandRequest request)
		{
			userRole.ShouldSatisfy(p => p.Matches(request));
		}
	}

	extension(UserRoleAddedEventRequest r)
	{
		public void ShouldSatisfy(AddUserRoleCommandRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleDeletedEventRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleCommandRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleAddedNotificationRequest r)
	{
		public void ShouldSatisfy(AddUserRoleCommandRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleDeletedNotificationRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleCommandRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}
}

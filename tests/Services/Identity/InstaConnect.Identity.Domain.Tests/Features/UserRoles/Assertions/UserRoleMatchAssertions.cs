using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;

public static class UserRoleMatchAssertions
{
	extension(UserRoleId response)
	{
		public void ShouldSatisfy(AddUserRoleCommand command, UserRole userRole)
		{
			response.ShouldSatisfy(p => p.Matches(command, userRole));
		}
	}

	extension(UserRoleCollectionResponse response)
	{
		public void ShouldSatisfy(
			GetAllUserRolesQuery query,
			User user,
			ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(query, user, userRoles));
		}

		public void ShouldSatisfy(
			GetAllUserRolesQuery query,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(query, user, userRoles, termTransformer));
		}
	}

	extension(UserRole userRole)
	{
		public void ShouldSatisfy(AddUserRoleCommand command)
		{
			userRole.ShouldSatisfy(p => p.Matches(command));
		}
	}

	extension(UserRoleAddedEventRequest r)
	{
		public void ShouldSatisfy(AddUserRoleCommand command, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(command, entity));
		}
	}

	extension(UserRoleDeletedEventRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleCommand command, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(command, entity));
		}
	}

	extension(UserRoleAddedNotificationRequest r)
	{
		public void ShouldSatisfy(AddUserRoleCommand command, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(command, entity));
		}
	}

	extension(UserRoleDeletedNotificationRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleCommand command, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(command, entity));
		}
	}
}

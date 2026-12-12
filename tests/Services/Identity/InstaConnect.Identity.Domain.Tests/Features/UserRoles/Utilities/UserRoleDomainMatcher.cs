using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleDomainMatcher
{
	extension(DeleteUserRoleCommand command)
	{
		public UserRole IsUserRole()
		{
			return Matcher.Is<UserRole>(p => p.Matches(command));
		}

		public UserRoleDeletedEventRequest IsUserRoleDeletedEventRequest(UserRole userRole)
		{
			return Matcher.Is<UserRoleDeletedEventRequest>(p => p.Matches(command, userRole));
		}

		public UserRoleDeletedNotificationRequest IsUserRoleDeletedNotificationRequest(UserRole userRole)
		{
			return Matcher.Is<UserRoleDeletedNotificationRequest>(p => p.Matches(command, userRole));
		}
	}

	extension(AddUserRoleCommand command)
	{
		public UserRole IsUserRole()
		{
			return Matcher.Is<UserRole>(p => p.Matches(command));
		}

		public UserRoleAddedEventRequest IsUserRoleAddedEventRequest(UserRole userRole)
		{
			return Matcher.Is<UserRoleAddedEventRequest>(p => p.Matches(command, userRole));
		}

		public UserRoleAddedNotificationRequest IsUserRoleAddedNotificationRequest(UserRole userRole)
		{
			return Matcher.Is<UserRoleAddedNotificationRequest>(p => p.Matches(command, userRole));
		}
	}
}

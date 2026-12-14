using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleEquals
{
	extension(UserRoleId response)
	{
		public bool Matches(
			AddUserRoleCommand command,
			UserRole userRole)
		{
			return response.Matches(userRole.Id);
		}
	}

	extension(UserRoleAddedEventRequest request)
	{
		public bool Matches(AddUserRoleCommand command, UserRole entity)
		{
			return request.UserRole.Matches(command, entity);
		}
	}

	extension(UserRoleDeletedEventRequest request)
	{
		public bool Matches(DeleteUserRoleCommand command, UserRole entity)
		{
			return request.UserRole.Matches(command, entity);
		}
	}

	extension(UserRoleEventRequest request)
	{
		public bool Matches(AddUserRoleCommand command, UserRole? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.Role == command.Role.GetName() &&
				   request.User.Matches(command, entity.User) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommand command, UserRole? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id.Id) &&
				   request.Role == command.Id.Role.GetName() &&
				   request.User.Matches(command, entity.User) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(UserEventRequest request)
	{
		public bool Matches(AddUserRoleCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}

	extension(UserRole userRole)
	{
		public bool Matches(AddUserRoleCommand command)
		{
			return userRole.Id.Matches(command.Id, command.Role) &&
				   userRole.CreatedAtUtc != default;
		}

		public bool Matches(DeleteUserRoleCommand command)
		{
			return userRole.Id.Matches(command.Id) &&
				   userRole.CreatedAtUtc != default;
		}

		public bool MatchesFilter(UserRolesFilterQuery query)
		{
			return userRole.Id.Id.Matches(query.Id);
		}
	}

	extension(UserRoleCollectionResponse response)
	{
		public bool Matches(
			GetAllUserRolesQuery query,
			User user,
			ICollection<UserRole> userRoles)
		{
			return response.MatchesCollectionResponse(query.Pagination, userRoles.Count(userRole => userRole.MatchesFilter(query.Filter))) &&
				   response.User.MatchesFull(user) &&
				   response.UserRoles.MatchesCollectionAndNotEmpty(query.Pagination,
														 userRoles,
														 response => response.Id,
														 userRole => userRole.Id,
														 (response, userRole) => response.MatchesWithoutUser(userRole),
														 userRole => userRole.MatchesFilter(query.Filter));
		}

		public bool Matches(
			GetAllUserRolesQuery query,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			return response.MatchesCollectionResponse(query.Pagination, userRoles.Count(userRole => userRole.MatchesFilter(query.Filter))) &&
				   response.User.MatchesFull(user) &&
				   response.UserRoles.MatchesSortedCollection(query.Pagination,
															   userRoles,
															   (response, userRole) => response.MatchesWithoutUser(userRole),
															   termTransformer,
															   userRole => userRole.MatchesFilter(query.Filter));
		}
	}

	extension(UserRoleAddedNotificationRequest request)
	{
		public bool Matches(AddUserRoleCommand command, UserRole entity)
		{
			return request.UserRole.Matches(command, entity);
		}
	}

	extension(UserRoleDeletedNotificationRequest request)
	{
		public bool Matches(DeleteUserRoleCommand command, UserRole entity)
		{
			return request.UserRole.Matches(command, entity);
		}
	}

	extension(UserRoleNotificationRequest request)
	{
		public bool Matches(AddUserRoleCommand command, UserRole? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.Role == command.Role.GetName() &&
				   request.User.Matches(command, entity.User) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommand command, UserRole? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id.Id) &&
				   request.Role == command.Id.Role.GetName() &&
				   request.User.Matches(command, entity.User) &&
				   request.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(UserNotificationRequest request)
	{
		public bool Matches(AddUserRoleCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommand command, User? entity)
		{
			return entity != null &&
				   request.Id.EqualsOrdinalIgnoreCase(command.Id.Id.Id) &&
				   request.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   request.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   request.FirstName == entity.FirstName &&
				   request.LastName == entity.LastName &&
				   request.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   request.CreatedAtUtc == entity.CreatedAtUtc &&
				   request.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}
}

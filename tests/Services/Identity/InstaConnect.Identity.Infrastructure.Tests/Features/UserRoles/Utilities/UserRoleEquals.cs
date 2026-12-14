using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Infrastructure.Tests.Features.Users.Utilities;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleEquals
{
	extension(UserRole p)
	{
		public bool Matches(
			UserRoleId id,
			UserRole userRole)
		{
			return p.Matches(userRole);
		}

		public bool MatchesFilter(UserRolesFilterQuery query)
		{
			return p.Id.Id.Matches(query.Id);
		}
	}

	extension(ICollection<UserRole> p)
	{
		public bool Matches(
			ICollection<UserRoleId> ids,
			ICollection<UserRole> userRoles)
		{
			return p.Matches(userRoles);
		}
	}

	extension(UserRoleResponse? response)
	{
		public bool Matches(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRole userRole)
		{
			return response.MatchesFull(userRole);
		}
	}

	extension(ICollection<UserRoleResponse> response)
	{
		public bool MatchesWithoutUser(
			UserRolesPaginationQuery paginationQuery,
			Func<UserRoleResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			ICollection<UserRole> userRoles)
		{
			return response.MatchesCollectionAndNotEmpty(paginationQuery,
											  userRoles,
											  response => response.Id,
											  userRole => userRole.Id,
											  matches,
											  matchesFilter);
		}

		public bool MatchesWithoutUser(
			UserRolesPaginationQuery paginationQuery,
			Func<UserRoleResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			return response.MatchesSortedCollection(paginationQuery,
													userRoles,
													matches,
													termTransformer,
													matchesFilter);
		}

		public bool Matches(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			ICollection<UserRole> userRoles)
		{
			return response.MatchesWithoutUser(
					   paginationQuery,
					   (response, userRole) => response.MatchesWithoutUser(userRole),
					   userRole => userRole.MatchesFilter(filterQuery),
					   userRoles);
		}

		public bool Matches(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			return response.MatchesWithoutUser(
					   paginationQuery,
					   (response, userRole) => response.MatchesWithoutUser(userRole),
					   userRole => userRole.MatchesFilter(filterQuery),
					   userRoles,
					   termTransformer);
		}
	}

	extension(long response)
	{
		public bool Matches(
			UserRolesFilterQuery filterQuery,
			ICollection<UserRole> userRoles)
		{
			return response == userRoles.Count(userRole => userRole.MatchesFilter(filterQuery));
		}
	}

	extension(bool response)
	{
		public bool Matches(UserRoleId id, UserRole? userRole)
		{
			return response == (userRole != null);
		}
	}
}

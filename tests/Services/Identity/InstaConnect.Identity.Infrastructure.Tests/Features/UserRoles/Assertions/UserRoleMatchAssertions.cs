using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Assertions;

public static class UserRoleMatchAssertions
{
	extension(UserRole response)
	{
		public void ShouldSatisfy(UserRoleId id, UserRole userRole)
		{
			response.ShouldSatisfy(p => p.Matches(id, userRole));
		}
	}

	extension(ICollection<UserRole> response)
	{
		public void ShouldSatisfy(ICollection<UserRoleId> ids, ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(ids, userRoles));
		}
	}

	extension(UserRoleResponse response)
	{
		public void ShouldSatisfy(UserRoleId id, CurrentUserQuery currentUserQuery, UserRole userRole)
		{
			response.ShouldSatisfy(p => p.Matches(id, currentUserQuery, userRole));
		}
	}

	extension(ICollection<UserRoleResponse> response)
	{
		public void ShouldSatisfy(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(filterQuery, sortingQuery, paginationQuery, currentUserQuery, userRoles));
		}

		public void ShouldSatisfy(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(filterQuery, sortingQuery, paginationQuery, currentUserQuery, userRoles, termTransformer));
		}
	}

	extension(long response)
	{
		public void ShouldSatisfy(
			UserRolesFilterQuery filterQuery,
			ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(filterQuery, userRoles));
		}
	}

	extension(bool response)
	{
		public void ShouldSatisfy(UserRoleId id, UserRole? userRole)
		{
			response.ShouldSatisfy(p => p.Matches(id, userRole));
		}
	}
}

using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleMapper
{
	extension(UserRole userRole)
	{
		public UserRoleResponse ToResponse(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			return userRole.ToFullResponse();
		}
	}

	extension(ICollection<UserRole> userRoles)
	{
		public ICollection<UserRoleResponse> ToResponse(
			UserRolesFilterQuery filterQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			return userRoles.Filter(paginationQuery, userRole => userRole.MatchesFilter(filterQuery), userRole => userRole.ToResponseWithoutUser());
		}

		public long ToTotalCountResponse(
			UserRolesFilterQuery filterQuery)
		{
			return userRoles.Count(userRole => userRole.MatchesFilter(filterQuery));
		}
	}
}

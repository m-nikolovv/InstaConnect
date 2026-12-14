using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleMapper
{
	extension(User user)
	{
		public UserResponse ToResponse(
			GetAllUserRolesQuery query)
		{
			return user.ToFullResponse();
		}
	}

	extension(UserRole userRole)
	{
		public UserRole To(AddUserRoleCommand command)
		{
			return new(
				new(command.Id, command.Role),
				userRole.CreatedAtUtc);
		}

		public UserRoleId ToResponse(
			AddUserRoleCommand command)
		{
			return userRole.ToId();
		}
	}

	extension(ICollection<UserRole> userRoles)
	{
		public ICollection<UserRoleResponse> ToResponse(
			GetAllUserRolesQuery query)
		{
			return userRoles.Filter(query.Pagination, userRole => userRole.MatchesFilter(query.Filter), userRole => userRole.ToResponseWithoutUser());
		}

		public long ToTotalCountResponse(
			GetAllUserRolesQuery query)
		{
			return userRoles.Count(userRole => userRole.MatchesFilter(query.Filter));
		}
	}
}

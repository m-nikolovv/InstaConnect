using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleMapper
{
	extension(UserRole userRole)
	{
		public UserRoleId ToId(
)
		{
			return userRole.Id;
		}

		public UserRoleResponse ToFullResponse()
		{
			return new(userRole.Id,
					   userRole.User?.ToFullResponse(),
					   userRole.CreatedAtUtc);
		}

		public UserRoleResponse ToResponseWithoutUser()
		{
			return new(userRole.Id,
					   null,
					   userRole.CreatedAtUtc);
		}
	}

	extension(ICollection<UserRole> userRoles)
	{
		public ICollection<UserRoleResponse> ToFullResponse()
		{
			return [.. userRoles.Select(userRole => userRole.ToFullResponse())];
		}
	}
}

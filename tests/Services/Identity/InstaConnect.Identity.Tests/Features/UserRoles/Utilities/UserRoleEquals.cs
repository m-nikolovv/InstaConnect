using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleEquals
{
	extension(UserRole entity)
	{
		public bool Matches(UserRole e)
		{
			return entity.Id.Matches(e.Id) &&
				   entity.CreatedAtUtc == e.CreatedAtUtc;
		}
	}

	extension(ICollection<UserRole> entities)
	{
		public bool Matches(ICollection<UserRole> userRoles)
		{
			return entities.MatchesCollectionAndNotEmpty(
				userRoles,
				u => u.Id,
				u => u.Id,
				(entity, userRole) => entity.Matches(userRole));
		}
	}

	extension(UserRoleId p)
	{
		public bool Matches(UserRoleId id)
		{
			return p.Matches(id.Id, id.Role);
		}

		public bool Matches(UserId id, Role role)
		{
			return p.Matches(id.Id, role);
		}

		public bool Matches(string id, Role role)
		{
			return p.Id.Matches(id) &&
				   p.Role == role;
		}
	}

	extension(UserRoleResponse? response)
	{
		public bool MatchesFull(UserRole? userRole)
		{
			return response != null &&
				   userRole != null &&
				   userRole.Id.Matches(response.Id) &&
				   response.User.MatchesFull(userRole.User) &&
				   userRole.CreatedAtUtc == response.CreatedAtUtc;
		}

		public bool MatchesWithoutUser(UserRole? userRole)
		{
			return response != null &&
				   userRole != null &&
				   userRole.Id.Matches(response.Id) &&
				   response.User == null &&
				   userRole.CreatedAtUtc == response.CreatedAtUtc;
		}
	}
}

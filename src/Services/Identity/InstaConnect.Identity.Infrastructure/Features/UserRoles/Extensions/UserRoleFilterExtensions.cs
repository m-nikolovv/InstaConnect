namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

internal static class UserRoleFilterExtensions
{
	extension(UserRolesFilterQuery filter)
	{
		public FilterDefinition<UserRole> GetFilter()
		{
			return filter.Id.GetFilterForIdEquals<UserRole>(p => p.Id.Id.Id);
		}
	}

	extension(UserRoleId filter)
	{
		public FilterDefinition<UserRole> GetFilter()
		{
			return filter.GetFilterForIdEquals<UserRole>(p => p.Id.Id.Id, p => p.Id.Role);
		}

		public FilterDefinition<T> GetFilterForIdEquals<T>(
			Expression<Func<T, object>> idField,
			Expression<Func<T, object>> roleField)
		{
			var id = filter.Id.GetFilterForIdEquals(idField);
			var role = Builders<T>.Filter.EqualsValue(roleField, filter.Role);

			return Builders<T>.Filter.AndAll(id, role);
		}
	}

	extension(IEnumerable<UserRoleId> filter)
	{
		public FilterDefinition<UserRole> GetFilter()
		{
			return filter.GetFilterForIdRange<UserRole>(p => p.Id.Id.Id, p => p.Id.Role);
		}

		public FilterDefinition<T> GetFilterForIdRange<T>(
			Expression<Func<T, object>> idField,
			Expression<Func<T, object>> roleField)
		{
			return Builders<T>.Filter.OrRange(filter.Select(item => item.GetFilterForIdEquals(idField, roleField)));
		}
	}

	extension(UserId filter)
	{
		public FilterDefinition<UserRole> GetUserRoleByParentFilter()
		{
			return filter.GetFilterForIdEquals<UserRole>(p => p.Id.Id.Id);
		}
	}
}

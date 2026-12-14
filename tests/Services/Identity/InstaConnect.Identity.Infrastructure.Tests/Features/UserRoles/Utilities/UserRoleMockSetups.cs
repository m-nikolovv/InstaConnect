using InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockSetups
{
	extension(IUserRoleCollection collection)
	{
		public void SetupAggregateFluent(
			UserRoleId id,
			IUserRoleFluent fluent)
		{
			collection.SetupAggregateFluent(fluent);
		}

		public void SetupAggregateFluent(
			ICollection<UserRoleId> ids,
			IUserRoleFluent fluent)
		{
			collection.SetupAggregateFluent(fluent);
		}

		public void SetupAggregateFluent(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			IUserRoleFluent fluent)
		{
			collection.SetupAggregateFluent(fluent);
		}

		public void SetupAggregateFluent(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			IUserRoleFluent fluent)
		{
			collection.SetupAggregateFluent(fluent);
		}

		public void SetupAggregateFluent(
			UserRolesFilterQuery filterQuery,
			IUserRoleFluent fluent)
		{
			collection.SetupAggregateFluent(fluent);
		}

		public void SetupAggregateFluent(IUserRoleFluent fluent)
		{
			collection.AggregateFluent().ReturnsResponse(fluent);
		}
	}

	extension(IUserRoleFluent fluent)
	{
		public void SetupGetCountAsync(
			UserRolesFilterQuery filterQuery,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			fluent.SetupGetCountAsync(userRoles.ToTotalCountResponse(filterQuery), cancellationToken);
		}

		public void SetupAnyAsync(
			UserRoleId id,
			UserRole? userRole,
			CancellationToken cancellationToken)
		{
			fluent.SetupAnyAsync(userRole != null, cancellationToken);
		}

		public void SetupInclude(
			UserRoleId id,
			UserRoleInclude include)
		{
			fluent.SetupInclude(include);
		}

		public void SetupInclude(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRoleInclude include)
		{
			fluent.SetupInclude(include);
		}

		public void SetupInclude(UserRoleInclude include)
		{
			fluent.Include(include).ReturnsResponse(fluent);
		}

		public void SetupMatch(UserRoleId id)
		{
			fluent.Match(id).ReturnsResponse(fluent);
		}

		public void SetupMatch(ICollection<UserRoleId> ids)
		{
			fluent.Match(ids).ReturnsResponse(fluent);
		}

		public void SetupMatch(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			fluent.SetupMatch(id);
		}

		public void SetupMatch(UserRolesFilterQuery filterQuery)
		{
			fluent.Match(filterQuery).ReturnsResponse(fluent);
		}

		public void SetupMatch(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.SetupMatch(filterQuery);
		}

		public void SetupProjectToFullResponse(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			IUserRoleResponseFluent responseFluent)
		{
			fluent.SetupProjectToFullResponse(currentUserQuery, responseFluent);
		}

		public void SetupProjectToFullResponse(
			CurrentUserQuery currentUserQuery,
			IUserRoleResponseFluent responseFluent)
		{
			fluent.ProjectToFullResponse(currentUserQuery).ReturnsResponse(responseFluent);
		}

		public void SetupProjectToResponseWithoutUser(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			IUserRoleResponseFluent responseFluent)
		{
			fluent.SetupProjectToResponseWithoutUser(currentUserQuery, responseFluent);
		}

		public void SetupProjectToResponseWithoutUser(
			CurrentUserQuery currentUserQuery,
			IUserRoleResponseFluent responseFluent)
		{
			fluent.ProjectToResponseWithoutUser(currentUserQuery).ReturnsResponse(responseFluent);
		}

		public void SetupFirstOrDefaultAsync(
			UserRoleId id,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			fluent.SetupFirstOrDefaultAsync(userRole, cancellationToken);
		}

		public void SetupToListAsync(
			ICollection<UserRoleId> ids,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			fluent.SetupToListAsync(userRoles, cancellationToken);
		}
	}

	extension(IUserRoleResponseFluent fluent)
	{
		public void SetupSort(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.SetupSort(sortingQuery);
		}

		public void SetupSort(UserRolesSortingQuery sortingQuery)
		{
			fluent.Sort(sortingQuery).ReturnsResponse(fluent);
		}

		public void SetupPaginate(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.SetupPaginate(paginationQuery);
		}

		public void SetupPaginate(UserRolesPaginationQuery paginationQuery)
		{
			fluent.Paginate(paginationQuery).ReturnsResponse(fluent);
		}

		public void SetupToListAsync(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			fluent.SetupToListAsync(userRoles.ToResponse(filterQuery, paginationQuery, currentUserQuery), cancellationToken);
		}

		public void SetupFirstOrDefaultAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			fluent.SetupFirstOrDefaultAsync(userRole.ToResponse(id, currentUserQuery), cancellationToken);
		}

		public void RemoveFirstOrDefaultAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			fluent.SetupFirstOrDefaultAsync(null, cancellationToken);
		}
	}

	extension(IUserRoleCacheHandler cacheHandler)
	{
		public void SetupGetByIdAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			cacheHandler.GetByIdAsync(id, currentUserQuery.Id, cancellationToken).ReturnsTaskResponse(userRole.ToResponse(id, currentUserQuery));
		}
	}
}

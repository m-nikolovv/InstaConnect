using InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Assertions;

public static class UserRoleMockAssertions
{
	extension(IUserRoleCollection collection)
	{
		public void ShouldHaveReceivedOneAggregateFluent(UserRoleId id)
		{
			collection.ShouldHaveReceivedOneAggregateFluent();
		}

		public void ShouldHaveReceivedOneAggregateFluent(ICollection<UserRoleId> ids)
		{
			collection.ShouldHaveReceivedOneAggregateFluent();
		}

		public void ShouldHaveReceivedOneAggregateFluent(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			collection.ShouldHaveReceivedOneAggregateFluent();
		}

		public void ShouldHaveReceivedOneAggregateFluent(UserRolesFilterQuery filterQuery)
		{
			collection.ShouldHaveReceivedOneAggregateFluent();
		}

		public void ShouldHaveReceivedOneAggregateFluent(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			collection.ShouldHaveReceivedOneAggregateFluent();
		}

		public void ShouldHaveReceivedOneAggregateFluent()
		{
			collection.ShouldHaveReceivedOne().AggregateFluent();
		}

		public void ShouldHaveReceivedZeroAggregateFluent(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			collection.ShouldHaveReceivedZero().AggregateFluent();
		}

		public async Task ShouldHaveReceivedOneAddAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await collection.ShouldHaveReceivedOne().AddAsync(userRole, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddRangeAsync(
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			await collection.ShouldHaveReceivedOne().AddRangeAsync(userRoles, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await collection.ShouldHaveReceivedOne().DeleteAsync(userRole, cancellationToken);
		}
	}

	extension(IUserRoleFluent fluent)
	{
		public void ShouldHaveReceivedOneMatch(UserRolesFilterQuery filterQuery)
		{
			fluent.ShouldHaveReceivedOne().Match(filterQuery);
		}

		public void ShouldHaveReceivedOneMatch(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOneMatch(filterQuery);
		}

		public void ShouldHaveReceivedOneMatch(UserRoleId id)
		{
			fluent.ShouldHaveReceivedOne().Match(id);
		}

		public void ShouldHaveReceivedOneMatch(ICollection<UserRoleId> ids)
		{
			fluent.ShouldHaveReceivedOne().Match(ids);
		}

		public void ShouldHaveReceivedOneMatch(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOneMatch(id);
		}

		public void ShouldHaveReceivedZeroMatch(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedZero().Match(id);
		}

		public void ShouldHaveReceivedOneInclude(
			UserRoleId id,
			UserRoleInclude include)
		{
			fluent.ShouldHaveReceivedOneInclude(include);
		}

		public void ShouldHaveReceivedOneInclude(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRoleInclude include)
		{
			fluent.ShouldHaveReceivedOneInclude(include);
		}

		public void ShouldHaveReceivedOneInclude(UserRoleInclude include)
		{
			fluent.ShouldHaveReceivedOne().Include(include);
		}

		public void ShouldHaveReceivedZeroInclude(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			UserRoleInclude include)
		{
			fluent.ShouldHaveReceivedZero().Include(include);
		}

		public void ShouldHaveReceivedOneProjectToFullResponse(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOneProjectToFullResponse(currentUserQuery);
		}

		public void ShouldHaveReceivedOneProjectToFullResponse(CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOne().ProjectToFullResponse(currentUserQuery);
		}

		public void ShouldHaveReceivedZeroProjectToFullResponse(
			UserRoleId id,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedZero().ProjectToFullResponse(currentUserQuery);
		}

		public void ShouldHaveReceivedOneProjectToResponseWithoutUser(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOneProjectToResponseWithoutUser(currentUserQuery);
		}

		public void ShouldHaveReceivedOneProjectToResponseWithoutUser(CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOne().ProjectToResponseWithoutUser(currentUserQuery);
		}

		public async Task ShouldHaveReceivedOneAnyAsync(
			UserRoleId id,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneAnyAsync(cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetCountAsync(
			UserRolesFilterQuery filterQuery,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneGetCountAsync(cancellationToken);
		}

		public async Task ShouldHaveReceivedOneFirstOrDefaultAsync(
			UserRoleId id,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(cancellationToken);
		}

		public async Task ShouldHaveReceivedOneToListAsync(
			ICollection<UserRoleId> ids,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneToListAsync(cancellationToken);
		}
	}

	extension(IUserRoleResponseFluent fluent)
	{
		public void ShouldHaveReceivedOneSort(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOneSort(sortingQuery);
		}

		public void ShouldHaveReceivedOneSort(UserRolesSortingQuery sortingQuery)
		{
			fluent.ShouldHaveReceivedOne().Sort(sortingQuery);
		}

		public void ShouldHaveReceivedOnePaginate(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery)
		{
			fluent.ShouldHaveReceivedOnePaginate(paginationQuery);
		}

		public void ShouldHaveReceivedOnePaginate(UserRolesPaginationQuery paginationQuery)
		{
			fluent.ShouldHaveReceivedOne().Paginate(paginationQuery);
		}

		public async Task ShouldHaveReceivedOneFirstOrDefaultAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneFirstOrDefaultAsync(cancellationToken);
		}

		public async Task ShouldHaveReceivedZeroFirstOrDefaultAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedZero().FirstOrDefaultAsync(cancellationToken);
		}

		public async Task ShouldHaveReceivedOneToListAsync(
			UserRolesFilterQuery filterQuery,
			UserRolesSortingQuery sortingQuery,
			UserRolesPaginationQuery paginationQuery,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await fluent.ShouldHaveReceivedOneToListAsync(cancellationToken);
		}
	}

	extension(IUserRoleCacheHandler cacheHandler)
	{
		public async Task ShouldHaveReceivedOneGetByIdAsync(
			UserRoleId id,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await cacheHandler.ShouldHaveReceivedOne().GetByIdAsync(id, currentUserQuery.Id, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddAsync(
			UserRole userRole,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await cacheHandler.ShouldHaveReceivedOne().AddAsync(userRole.IsUserRoleResponse(currentUserQuery), currentUserQuery.Id, cancellationToken);
		}

		public async Task ShouldHaveReceivedZeroAddAsync(
			UserRole userRole,
			CurrentUserQuery currentUserQuery,
			CancellationToken cancellationToken)
		{
			await cacheHandler.ShouldHaveReceivedZero().AddAsync(userRole.IsUserRoleResponse(currentUserQuery), currentUserQuery.Id, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await cacheHandler.ShouldHaveReceivedOne().DeleteAsync(userRole.Id, cancellationToken);
		}
	}
}

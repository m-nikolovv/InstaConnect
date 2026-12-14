using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;
using InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public IUserRoleQueryRepository GetRoleQueryRepository()
		{
			return serviceProvider.GetRequiredService<IUserRoleQueryRepository>();
		}

		public IUserRoleCommandRepository GetRoleCommandRepository()
		{
			return serviceProvider.GetRequiredService<IUserRoleCommandRepository>();
		}

		public IUserRoleIncludeBuilderFactory GetRoleIncludeBuilderFactory()
		{
			return serviceProvider.GetRequiredService<IUserRoleIncludeBuilderFactory>();
		}

		public IUserRoleCollection GetRoleCollection()
		{
			return serviceProvider.GetRequiredService<IUserRoleCollection>();
		}

		public IUserRoleCacheHandler GetRoleCacheHandler()
		{
			return serviceProvider.GetRequiredService<IUserRoleCacheHandler>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IUserRoleQueryRepository GetRoleQueryRepository()
		{
			return serviceScope.ServiceProvider.GetRoleQueryRepository();
		}

		public IUserRoleCommandRepository GetRoleCommandRepository()
		{
			return serviceScope.ServiceProvider.GetRoleCommandRepository();
		}

		public IUserRoleIncludeBuilderFactory GetRoleIncludeBuilderFactory()
		{
			return serviceScope.ServiceProvider.GetRoleIncludeBuilderFactory();
		}

		public IUserRoleCacheHandler GetRoleCacheHandler()
		{
			return serviceScope.ServiceProvider.GetRoleCacheHandler();
		}

		public async Task<UserRole?> GetByIdAsync(
			UserRoleId id,
			CancellationToken cancellationToken)
		{
			var roleInclude = serviceScope.GetRoleIncludeBuilderFactory().Create().WithUser().Build();

			return (await serviceScope.GetRoleCommandRepository().GetByIdAsync(id, roleInclude, cancellationToken)).SetUser();
		}

		public async Task<ICollection<UserRole>> GetByIdRangeAsync(
			IEnumerable<UserRoleId> ids,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetRoleCommandRepository().GetByIdRangeAsync(ids, cancellationToken);
		}

		public async Task AddAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetRoleCommandRepository().AddAsync(userRole, cancellationToken);
		}

		public async Task AddRangeAsync(
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetRoleCommandRepository().AddRangeAsync(userRoles, cancellationToken);
		}

		public async Task DeleteAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetRoleCommandRepository().DeleteAsync(userRole, cancellationToken);
			await serviceScope.GetRoleCacheHandler().DeleteAsync(userRole.Id, cancellationToken);
		}

		public async Task<UserRoleResponse?> GetCacheByIdAsync(
			UserRoleId id,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetRoleCacheHandler().GetByIdAsync(id, currentUserId, cancellationToken);
		}

		public async Task SetupAddUserRoleAsync(
			ICollection<User> users,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(users, cancellationToken);
		}

		public async Task SetupDeleteUserRoleAsync(
			ICollection<User> users,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(users, cancellationToken);
			await serviceScope.AddAsync(userRole, cancellationToken);
		}

		public async Task SetupDeleteUserRoleCacheAsync(
			UserRole userRole,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserRoleCacheAsync(userRole, currentUserId, cancellationToken);
		}

		public async Task SetupDeleteUserRoleCacheAsync(
			UserRole userRole,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.SetupDeleteUserRoleCacheAsync(userRole, currentUserId.Id, cancellationToken);
		}

		public async Task SetupGetAllUserRolesAsync(
			ICollection<User> users,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddRangeAsync(users, cancellationToken);
			await serviceScope.AddRangeAsync(userRoles, cancellationToken);
		}

		public async Task SetupGetUserRoleByIdAsync(
			User user,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddAsync(user, cancellationToken);
			await serviceScope.AddAsync(userRole, cancellationToken);
		}

		public async Task AddUserRoleCacheAsync(
			UserRole userRole,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.GetRoleCacheHandler().AddAsync(userRole.ToFullResponse(), new(currentUserId), cancellationToken);
		}

		public async Task AddUserRoleCacheAsync(
			UserRole userRole,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserRoleCacheAsync(userRole, currentUserId.Id, cancellationToken);
		}

		public async Task AddUserRoleCacheRangeAsync(
			ICollection<UserRole> userRoles,
			string currentUserId,
			CancellationToken cancellationToken)
		{
			var responses = userRoles.ToFullResponse();

			await serviceScope.GetRoleCacheHandler().AddRangeAsync(responses, new(currentUserId), cancellationToken);
		}

		public async Task AddUserRoleCacheRangeAsync(
			ICollection<UserRole> userRoles,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			await serviceScope.AddUserRoleCacheRangeAsync(userRoles, currentUserId.Id, cancellationToken);
		}

		public async Task<ICollection<UserRoleResponse>> GetCacheByIdRangeAsync(
			IEnumerable<UserRoleId> ids,
			UserId currentUserId,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetRoleCacheHandler().GetByIdRangeAsync(ids, currentUserId, cancellationToken);
		}
	}
}

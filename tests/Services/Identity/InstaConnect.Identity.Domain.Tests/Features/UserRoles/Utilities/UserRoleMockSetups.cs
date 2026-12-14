using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockSetups
{
	extension(IDateTimeProvider dateTimeProvider)
	{
		public void SetupGetOffsetUtcNow(UserRole userRole)
		{
			dateTimeProvider.SetupGetOffsetUtcNow(userRole.CreatedAtUtc);
		}
	}

	extension(IUserRoleFactory factory)
	{
		public void SetupCreate(
			AddUserRoleCommand command,
			UserRole userRole)
		{
			factory.SetupCreate(
				command.Id,
				command.Role,
				userRole.To(command));
		}

		public void SetupCreate(
			UserId id,
			Role role,
			UserRole userRole)
		{
			factory
				.Create(
					id,
					role)
				.ReturnsResponse(userRole);
		}
	}

	extension(IUserRoleCommandRepository repository)
	{
		public void SetupGetByIdAsync(
			DeleteUserRoleCommand command,
			UserRoleInclude include,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(command.Id, include, userRole, cancellationToken);
		}

		public void SetupGetByIdAsync(
			AddUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(userRole.Id, userRole, cancellationToken);
		}

		public void SetupGetByIdAsync(
			UserRoleId id,
			UserRoleInclude include,
			UserRole? userRole,
			CancellationToken cancellationToken)
		{
			repository
				.GetByIdAsync(id, include, cancellationToken)
				.ReturnsTaskResponse(userRole);
		}

		public void SetupGetByIdAsync(
			UserRoleId id,
			UserRole? userRole,
			CancellationToken cancellationToken)
		{
			repository
				.GetByIdAsync(id, cancellationToken)
				.ReturnsTaskResponse(userRole);
		}

		public void RemoveGetByIdAsync(
			AddUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(userRole.Id, null, cancellationToken);
		}

		public void RemoveGetByIdAsync(
			DeleteUserRoleCommand command,
			UserRoleInclude include,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(command.Id, include, null, cancellationToken);
		}
	}

	extension(IUserCommandRepository repository)
	{
		public void SetupGetByIdAsync(
			AddUserRoleCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(command.Id, user, cancellationToken);
		}

		public void RemoveGetByIdAsync(
			AddUserRoleCommand command,
			User user,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(command.Id, null, cancellationToken);
		}

		public void SetupExistsByIdAsync(
			DeleteUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			repository.SetupExistsByIdAsync(command.Id.Id, true, cancellationToken);
		}

		public void RemoveExistsByIdAsync(
			DeleteUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			repository.SetupExistsByIdAsync(command.Id.Id, false, cancellationToken);
		}
	}

	extension(IUserQueryRepository repository)
	{
		public void SetupGetByIdAsync(
			GetAllUserRolesQuery query,
			User user,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(query.Filter.Id, query.Current, user.ToResponse(query), cancellationToken);
		}

		public void RemoveGetByIdAsync(
			GetAllUserRolesQuery query,
			User user,
			CancellationToken cancellationToken)
		{
			repository.SetupGetByIdAsync(query.Filter.Id, query.Current, null, cancellationToken);
		}
	}

	extension(IUserRoleQueryRepository repository)
	{
		public void SetupGetAllAsync(
			GetAllUserRolesQuery query,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			repository.SetupGetAllAsync(query.Filter, query.Sorting, query.Pagination, query.Current, userRoles.ToResponse(query), cancellationToken);
		}

		public void SetupGetAllAsync(
			UserRolesFilterQuery filter,
			UserRolesSortingQuery sorting,
			UserRolesPaginationQuery pagination,
			CurrentUserQuery current,
			ICollection<UserRoleResponse> responses,
			CancellationToken cancellationToken)
		{
			repository
				.GetAllAsync(filter, sorting, pagination, current, cancellationToken)
				.ReturnsTaskResponse(responses);
		}

		public void SetupGetTotalCountAsync(
			GetAllUserRolesQuery query,
			ICollection<UserRole> userRoles,
			CancellationToken cancellationToken)
		{
			repository.SetupGetTotalCountAsync(query.Filter, userRoles.ToTotalCountResponse(query), cancellationToken);
		}

		public void SetupGetTotalCountAsync(
			UserRolesFilterQuery filter,
			long totalCount,
			CancellationToken cancellationToken)
		{
			repository
				.GetTotalCountAsync(filter, cancellationToken)
				.ReturnsTaskResponse(totalCount);
		}
	}
}

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Events.Features.Events.Abstractions;
using InstaConnect.Identity.Domain.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Domain.Tests.Features.Users.Assertions;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;

public static class UserRoleMockAssertions
{
	extension(IUserRoleFactory factory)
	{
		public void ShouldHaveReceivedOneCreate(
			AddUserRoleCommand command)
		{
			factory.ShouldHaveReceivedOneCreate(
				command.Id,
				command.Role);
		}

		public void ShouldHaveReceivedOneCreate(
			UserId id,
			Role role)
		{
			factory.ShouldHaveReceivedOne().Create(
				id,
				role);
		}
	}

	extension(IUserRoleCommandRepository repository)
	{
		public async Task ShouldHaveReceivedOneGetByIdAsync(
			AddUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetByIdAsync(
				userRole.Id,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetByIdAsync(
			DeleteUserRoleCommand command,
			UserRoleInclude include,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetByIdAsync(
				command.Id,
				include,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetByIdAsync(
			UserRoleId id,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().GetByIdAsync(
				id,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetByIdAsync(
			UserRoleId id,
			UserRoleInclude include,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().GetByIdAsync(
				id,
				include,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddAsync(
			AddUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneAddAsync(command.IsUserRole(), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().AddAsync(userRole, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			DeleteUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneDeleteAsync(command.IsUserRole(), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().DeleteAsync(userRole, cancellationToken);
		}
	}

	extension(IUserCommandRepository repository)
	{
		public async Task ShouldHaveReceivedOneGetByIdAsync(
			AddUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetByIdAsync(
				command.Id,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneExistsByIdAsync(
			DeleteUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneExistsByIdAsync(
				command.Id.Id,
				cancellationToken);
		}
	}

	extension(IUserQueryRepository repository)
	{
		public async Task ShouldHaveReceivedOneGetByIdAsync(
			GetAllUserRolesQuery query,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetByIdAsync(
				query.Filter.Id,
				query.Current,
				cancellationToken);
		}
	}

	extension(IUserRoleQueryRepository repository)
	{
		public async Task ShouldHaveReceivedOneGetAllAsync(
			GetAllUserRolesQuery query,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetAllAsync(
				query.Filter,
				query.Sorting,
				query.Pagination,
				query.Current,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetAllAsync(
			UserRolesFilterQuery filter,
			UserRolesSortingQuery sorting,
			UserRolesPaginationQuery pagination,
			CurrentUserQuery current,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().GetAllAsync(
				filter,
				sorting,
				pagination,
				current,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetTotalCountAsync(
			GetAllUserRolesQuery query,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOneGetTotalCountAsync(
				query.Filter,
				cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetTotalCountAsync(
			UserRolesFilterQuery filter,
			CancellationToken cancellationToken)
		{
			await repository.ShouldHaveReceivedOne().GetTotalCountAsync(
				filter,
				cancellationToken);
		}
	}

	extension(IEventPublisher eventPublisher)
	{
		public async Task ShouldHaveReceivedOnePublishAsync(
			AddUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await eventPublisher.ShouldHaveReceivedOnePublishAsync(command.IsUserRoleAddedEventRequest(userRole), cancellationToken);
		}

		public async Task ShouldHaveReceivedOnePublishAsync(
			DeleteUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await eventPublisher.ShouldHaveReceivedOnePublishAsync(command.IsUserRoleDeletedEventRequest(userRole), cancellationToken);
		}
	}

	extension(IUserRoleNotificationService notificationService)
	{
		public async Task ShouldHaveReceivedOneAddedAsync(
			AddUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await notificationService.ShouldHaveReceivedOneAddedAsync(command.IsUserRoleAddedNotificationRequest(userRole), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddedAsync(
			UserRoleAddedNotificationRequest request,
			CancellationToken cancellationToken)
		{
			await notificationService.ShouldHaveReceivedOne().AddedAsync(request, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeletedAsync(
			DeleteUserRoleCommand command,
			UserRole userRole,
			CancellationToken cancellationToken)
		{
			await notificationService.ShouldHaveReceivedOneDeletedAsync(command.IsUserRoleDeletedNotificationRequest(userRole), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeletedAsync(
			UserRoleDeletedNotificationRequest request,
			CancellationToken cancellationToken)
		{
			await notificationService.ShouldHaveReceivedOne().DeletedAsync(request, cancellationToken);
		}
	}
}

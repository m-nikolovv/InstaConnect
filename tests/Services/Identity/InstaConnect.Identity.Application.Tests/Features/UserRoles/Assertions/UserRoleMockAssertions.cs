using InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Assertions;

public static class UserRoleMockAssertions
{
	extension(IUserRoleQueryService userRoleService)
	{
		public async Task ShouldHaveReceivedOneGetAllAsync(
		GetAllUserRolesQueryRequest request,
		CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOneGetAllAsync(request.IsGetAllUserRolesQuery(), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneGetAllAsync(
			GetAllUserRolesQuery query,
			CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOne().GetAllAsync(query, cancellationToken);
		}
	}

	extension(IUserRoleCommandService userRoleService)
	{
		public async Task ShouldHaveReceivedOneAddAsync(
		AddUserRoleCommandRequest request,
		CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOneAddAsync(request.IsAddUserRoleCommand(), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneAddAsync(
			AddUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOne().AddAsync(command, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			DeleteUserRoleCommandRequest request,
			CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOneDeleteAsync(request.IsDeleteUserRoleCommand(), cancellationToken);
		}

		public async Task ShouldHaveReceivedOneDeleteAsync(
			DeleteUserRoleCommand command,
			CancellationToken cancellationToken)
		{
			await userRoleService.ShouldHaveReceivedOne().DeleteAsync(command, cancellationToken);
		}
	}
}

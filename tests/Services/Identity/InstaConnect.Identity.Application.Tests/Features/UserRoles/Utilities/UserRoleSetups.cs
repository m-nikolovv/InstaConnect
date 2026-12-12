using InstaConnect.Identity.Application.Features.UserRoles.Models;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<UserRole?> GetByIdAsync(
		UserRoleIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new UserRoleId(new(id.Id), id.Role),
				cancellationToken);
		}

		public async Task<UserRole?> GetByIdAsync(
		AddUserRoleCommandResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}
	}
}

using InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Assertions;

public static class UserRoleExceptionAssertions
{
	extension(IUserRoleCommandService service)
	{
		public async Task ShouldThrowUserNotFoundExceptionAsync(
			AddUserRoleCommand request,
			CancellationToken cancellationToken)
		{
			var func = () => service.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Id,
				cancellationToken);
		}

		public async Task ShouldThrowUserNotFoundExceptionAsync(
			DeleteUserRoleCommand request,
			CancellationToken cancellationToken)
		{
			var func = () => service.DeleteAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Id.Id,
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleAlreadyExistsExceptionAsync(
			AddUserRoleCommand request,
			CancellationToken cancellationToken)
		{
			var func = () => service.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserRoleAlreadyExistsExceptionAsync(
				request,
				r => r.Id.Id,
				r => r.Role,
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleNotFoundExceptionAsync(
			DeleteUserRoleCommand request,
			CancellationToken cancellationToken)
		{
			var func = () => service.DeleteAsync(request, cancellationToken);

			await func.ShouldThrowUserRoleNotFoundExceptionAsync(
				request,
				r => r.Id,
				cancellationToken);
		}
	}

	extension(IUserRoleQueryService service)
	{
		public async Task ShouldThrowUserNotFoundExceptionAsync(
			GetAllUserRolesQuery request,
			CancellationToken cancellationToken)
		{
			var func = () => service.GetAllAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Filter.Id,
				cancellationToken);
		}
	}
}

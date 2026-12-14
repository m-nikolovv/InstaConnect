using InstaConnect.Identity.Presentation.Features.UserRoles.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Assertions;

public static class UserRoleExceptionAssertions
{
	extension(UserRoleCommandController controller)
	{
		public async Task ShouldThrowUserNotFoundExceptionAsync(
			AddUserRoleApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Id,
				cancellationToken);
		}

		public async Task ShouldThrowUserNotFoundExceptionAsync(
			DeleteUserRoleApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.DeleteAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Id,
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleAlreadyExistsExceptionAsync(
			AddUserRoleApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.AddAsync(request, cancellationToken);

			await func.ShouldThrowUserRoleAlreadyExistsExceptionAsync(
				request,
				r => r.Id,
				r => r.Body.Role,
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleNotFoundExceptionAsync(
			DeleteUserRoleApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.DeleteAsync(request, cancellationToken);

			await func.ShouldThrowUserRoleNotFoundExceptionAsync(
				request,
				r => r.Id,
				r => r.Role,
				cancellationToken);
		}
	}

	extension(UserRoleQueryController controller)
	{
		public async Task ShouldThrowUserNotFoundExceptionAsync(
			GetAllUserRolesApiRequest request,
			CancellationToken cancellationToken)
		{
			var func = () => controller.GetAllAsync(request, cancellationToken);

			await func.ShouldThrowUserNotFoundExceptionAsync(
				request,
				r => r.Id,
				cancellationToken);
		}
	}
}

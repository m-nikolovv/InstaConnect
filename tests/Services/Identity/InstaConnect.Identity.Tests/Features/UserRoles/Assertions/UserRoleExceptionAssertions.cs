using InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;

namespace InstaConnect.Identity.Tests.Features.UserRoles.Assertions;

public static class UserRoleExceptionAssertions
{
	extension(Func<Task> func)
	{
		public async Task ShouldThrowUserRoleNotFoundExceptionAsync<TRequest>(
			TRequest request,
			Func<TRequest, string> idPropertyExpression,
			Func<TRequest, Role> rolePropertyExpression,
			CancellationToken cancellationToken)
		{
			await func.ShouldThrowAsync<UserRoleNotFoundException>(
				UserRoleExceptionErrorMessages.GetNotFoundMessage(
					new(
						new(idPropertyExpression(request)),
						rolePropertyExpression(request))),
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleNotFoundExceptionAsync<TRequest>(
			TRequest request,
			Func<TRequest, UserRoleId> idPropertyExpression,
			CancellationToken cancellationToken)
		{
			await func.ShouldThrowAsync<UserRoleNotFoundException>(
				UserRoleExceptionErrorMessages.GetNotFoundMessage(idPropertyExpression(request)),
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleAlreadyExistsExceptionAsync<TRequest>(
			TRequest request,
			Func<TRequest, string> idPropertyExpression,
			Func<TRequest, Role> rolePropertyExpression,
			CancellationToken cancellationToken)
		{
			await func.ShouldThrowAsync<UserRoleAlreadyExistsException>(
				UserRoleExceptionErrorMessages.GetAlreadyExistsMessage(
					new(
						new(idPropertyExpression(request)),
						rolePropertyExpression(request))),
				cancellationToken);
		}

		public async Task ShouldThrowUserRoleAlreadyExistsExceptionAsync<TRequest>(
			TRequest request,
			Func<TRequest, UserRoleId> idPropertyExpression,
			CancellationToken cancellationToken)
		{
			await func.ShouldThrowAsync<UserRoleAlreadyExistsException>(
				UserRoleExceptionErrorMessages.GetAlreadyExistsMessage(idPropertyExpression(request)),
				cancellationToken);
		}
	}
}

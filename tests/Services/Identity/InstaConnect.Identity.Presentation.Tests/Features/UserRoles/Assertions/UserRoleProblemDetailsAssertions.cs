using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Assertions;

public static class UserRoleProblemDetailsAssertions
{
	extension(ApplicationProblemDetails problemDetails)
	{
		public void ShouldSatisfyUserNotFound(
			GetAllUserRolesApiRequest request)
		{
			problemDetails.ShouldSatisfyUserNotFound(
				request,
				r => r.Id);
		}

		public void ShouldSatisfyUserNotFound(
			AddUserRoleApiRequest request)
		{
			problemDetails.ShouldSatisfyUserNotFound(
				request,
				r => r.Id);
		}

		public void ShouldSatisfyUserNotFound(
			DeleteUserRoleApiRequest request)
		{
			problemDetails.ShouldSatisfyUserNotFound(
				request,
				r => r.Id);
		}

		public void ShouldSatisfyUserRoleAlreadyExists(
			AddUserRoleApiRequest request)
		{
			problemDetails.ShouldSatisfyUserRoleAlreadyExists(
				request,
				r => r.Id,
				r => r.Body.Role);
		}

		public void ShouldSatisfyUserRoleNotFound(
			DeleteUserRoleApiRequest request)
		{
			problemDetails.ShouldSatisfyUserRoleNotFound(
				request,
				r => r.Id,
				r => r.Role);
		}

		internal void ShouldSatisfyUserRoleNotFound<TRequest>(
			TRequest request,
			Func<TRequest, string> idPropertyExpression,
			Func<TRequest, Role> rolePropertyExpression)
		{
			problemDetails.ShouldSatisfyNotFound(
				UserRoleExceptionErrorMessages.GetNotFoundMessage(new UserRoleId(new UserId(idPropertyExpression(request)), rolePropertyExpression(request))));
		}

		internal void ShouldSatisfyUserRoleAlreadyExists<TRequest>(
			TRequest request,
			Func<TRequest, string> idPropertyExpression,
			Func<TRequest, Role> rolePropertyExpression)
		{
			problemDetails.ShouldSatisfyBadRequest(
				UserRoleExceptionErrorMessages.GetAlreadyExistsMessage(new UserRoleId(new UserId(idPropertyExpression(request)), rolePropertyExpression(request))));
		}
	}
}

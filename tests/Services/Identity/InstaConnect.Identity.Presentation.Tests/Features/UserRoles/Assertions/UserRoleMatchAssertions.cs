using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Events.Features.UserRoles;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Assertions;

public static class UserRoleMatchAssertions
{
	extension(AddUserRoleApiResponse response)
	{
		public void ShouldSatisfy(
		AddUserRoleApiRequest request,
		UserRole userRole)
		{
			response.ShouldSatisfy(p => p.Matches(request, userRole));
		}
	}

	extension(GetAllUserRolesApiResponse response)
	{
		public void ShouldSatisfy(
		GetAllUserRolesApiRequest request,
		User user,
		ICollection<UserRole> userRoles)
		{
			response.ShouldSatisfy(p => p.Matches(request, user, userRoles));
		}

		public void ShouldSatisfy(
			GetAllUserRolesApiRequest request,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(request, user, userRoles, termTransformer));
		}
	}

	extension(ActionResult<AddUserRoleApiResponse> response)
	{
		public void ShouldSatisfy(
		AddUserRoleApiRequest request,
		UserRole userRole)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, userRole));
		}
	}

	extension(ActionResult<GetAllUserRolesApiResponse> response)
	{
		public void ShouldSatisfy(
		GetAllUserRolesApiRequest request,
		User user,
		ICollection<UserRole> userRoles)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, user, userRoles));
		}

		public void ShouldSatisfy(
			GetAllUserRolesApiRequest request,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			response.ShouldBeActionResultAndSatisfy(p => p.Matches(request, user, userRoles, termTransformer));
		}
	}

	extension(UserRole userRole)
	{
		public void ShouldSatisfy(AddUserRoleApiRequest request)
		{
			userRole.ShouldSatisfy(p => p.Matches(request));
		}
	}

	extension(UserRoleAddedEventRequest r)
	{
		public void ShouldSatisfy(AddUserRoleApiRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleDeletedEventRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleApiRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleAddedNotificationRequest r)
	{
		public void ShouldSatisfy(AddUserRoleApiRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserRoleDeletedNotificationRequest r)
	{
		public void ShouldSatisfy(DeleteUserRoleApiRequest request, UserRole entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}
}

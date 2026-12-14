using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Assertions;

public static class UserRoleValidationAssertions
{
	extension(TestValidationResult<DeleteUserRoleCommandRequest> response)
	{
		public void ShouldHaveValidationErrorForId(
			DeleteUserRoleCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Id, messageTransformer);
		}

		public void ShouldHaveValidationErrorForRole(
			DeleteUserRoleCommandRequest request,
			IEnumMessageTransformer<Role> messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Role, messageTransformer);
		}
	}

	extension(TestValidationResult<AddUserRoleCommandRequest> response)
	{
		public void ShouldHaveValidationErrorForId(
			AddUserRoleCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Id, messageTransformer);
		}

		public void ShouldHaveValidationErrorForRole(
			AddUserRoleCommandRequest request,
			IEnumMessageTransformer<Role> messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Role, messageTransformer);
		}
	}

	extension(TestValidationResult<GetAllUserRolesQueryRequest> response)
	{
		public void ShouldHaveValidationErrorForId(
			GetAllUserRolesQueryRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Id, messageTransformer);
		}

		public void ShouldHaveValidationErrorForCurrentId(
			GetAllUserRolesQueryRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.CurrentId, messageTransformer);
		}

		public void ShouldHaveValidationErrorForPage(
			GetAllUserRolesQueryRequest request,
			IIntMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Page, messageTransformer);
		}

		public void ShouldHaveValidationErrorForPageSize(
			GetAllUserRolesQueryRequest request,
			IIntMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.PageSize, messageTransformer);
		}

		public void ShouldHaveValidationErrorForSortOrder(
			GetAllUserRolesQueryRequest request,
			IEnumMessageTransformer<CommonSortOrder> messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.SortOrder, messageTransformer);
		}

		public void ShouldHaveValidationErrorForSortTerm(
			GetAllUserRolesQueryRequest request,
			IEnumMessageTransformer<UserRolesSortTerm> messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.SortTerm, messageTransformer);
		}
	}
}

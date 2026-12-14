using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

public static class UserRolePresentationMatcher
{
	extension(GetAllUserRolesApiRequest request)
	{
		public GetAllUserRolesQueryRequest IsGetAllUserRolesQueryRequest()
		{
			return Matcher.Is<GetAllUserRolesQueryRequest>(p => p.Matches(request));
		}
	}

	extension(AddUserRoleApiRequest request)
	{
		public AddUserRoleCommandRequest IsAddUserRoleCommandRequest()
		{
			return Matcher.Is<AddUserRoleCommandRequest>(p => p.Matches(request));
		}
	}

	extension(DeleteUserRoleApiRequest request)
	{
		public DeleteUserRoleCommandRequest IsDeleteUserRoleCommandRequest()
		{
			return Matcher.Is<DeleteUserRoleCommandRequest>(p => p.Matches(request));
		}
	}
}

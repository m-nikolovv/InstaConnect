namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleApplicationMatcher
{
	extension(GetAllUserRolesQueryRequest request)
	{
		public GetAllUserRolesQuery IsGetAllUserRolesQuery()
		{
			return Matcher.Is<GetAllUserRolesQuery>(p => p.Matches(request));
		}
	}

	extension(AddUserRoleCommandRequest request)
	{
		public AddUserRoleCommand IsAddUserRoleCommand()
		{
			return Matcher.Is<AddUserRoleCommand>(p => p.Matches(request));
		}
	}

	extension(DeleteUserRoleCommandRequest request)
	{
		public DeleteUserRoleCommand IsDeleteUserRoleCommand()
		{
			return Matcher.Is<DeleteUserRoleCommand>(p => p.Matches(request));
		}
	}
}

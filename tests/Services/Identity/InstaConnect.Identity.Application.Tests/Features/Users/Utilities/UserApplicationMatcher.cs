namespace InstaConnect.Identity.Application.Tests.Features.Users.Utilities;

public static class UserApplicationMatcher
{
	extension(GetAllUsersQueryRequest request)
	{
		public GetAllUsersQuery IsGetAllUsersQuery()
		{
			return Matcher.Is<GetAllUsersQuery>(p => p.Matches(request));
		}
	}

	extension(GetUserByIdQueryRequest request)
	{
		public GetUserByIdQuery IsGetUserByIdQuery()
		{
			return Matcher.Is<GetUserByIdQuery>(p => p.Matches(request));
		}
	}

	extension(GetUserDetailsByIdQueryRequest request)
	{
		public GetUserByIdQuery IsGetUserByIdQuery()
		{
			return Matcher.Is<GetUserByIdQuery>(p => p.Matches(request));
		}
	}

	extension(AddUserCommandRequest request)
	{
		public AddUserCommand IsAddUserCommand()
		{
			return Matcher.Is<AddUserCommand>(p => p.Matches(request));
		}
	}

	extension(UpdateUserCommandRequest request)
	{
		public UpdateUserCommand IsUpdateUserCommand()
		{
			return Matcher.Is<UpdateUserCommand>(p => p.Matches(request));
		}
	}

	extension(DeleteUserCommandRequest request)
	{
		public DeleteUserCommand IsDeleteUserCommand()
		{
			return Matcher.Is<DeleteUserCommand>(p => p.Matches(request));
		}
	}
}

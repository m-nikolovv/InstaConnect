using InstaConnect.Identity.Application.Features.Users.Commands.Add;
using InstaConnect.Identity.Application.Features.Users.Commands.Delete;
using InstaConnect.Identity.Application.Features.Users.Commands.Update;
using InstaConnect.Identity.Application.Features.Users.Queries.GetAll;
using InstaConnect.Identity.Application.Features.Users.Queries.GetById;
using InstaConnect.Identity.Application.Features.Users.Queries.GetDetailsById;

namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Utilities;

public static class UserPresentationMatcher
{
	extension(GetAllUsersApiRequest request)
	{
		public GetAllUsersQueryRequest IsGetAllUsersQueryRequest()
		{
			return Matcher.Is<GetAllUsersQueryRequest>(p => p.Matches(request));
		}
	}

	extension(GetUserByIdApiRequest request)
	{
		public GetUserByIdQueryRequest IsGetUserByIdQueryRequest()
		{
			return Matcher.Is<GetUserByIdQueryRequest>(p => p.Matches(request));
		}
	}

	extension(GetCurrentUserByIdApiRequest request)
	{
		public GetUserByIdQueryRequest IsGetUserByIdQueryRequest()
		{
			return Matcher.Is<GetUserByIdQueryRequest>(p => p.Matches(request));
		}
	}

	extension(GetUserDetailsByIdApiRequest request)
	{
		public GetUserDetailsByIdQueryRequest IsGetUserDetailsByIdQueryRequest()
		{
			return Matcher.Is<GetUserDetailsByIdQueryRequest>(p => p.Matches(request));
		}
	}

	extension(GetCurrentUserDetailsByIdApiRequest request)
	{
		public GetUserDetailsByIdQueryRequest IsGetUserDetailsByIdQueryRequest()
		{
			return Matcher.Is<GetUserDetailsByIdQueryRequest>(p => p.Matches(request));
		}
	}

	extension(AddUserApiRequest request)
	{
		public AddUserCommandRequest IsAddUserCommandRequest()
		{
			return Matcher.Is<AddUserCommandRequest>(p => p.Matches(request));
		}
	}

	extension(UpdateCurrentUserApiRequest request)
	{
		public UpdateUserCommandRequest IsUpdateUserCommandRequest()
		{
			return Matcher.Is<UpdateUserCommandRequest>(p => p.Matches(request));
		}
	}

	extension(DeleteUserApiRequest request)
	{
		public DeleteUserCommandRequest IsDeleteUserCommandRequest()
		{
			return Matcher.Is<DeleteUserCommandRequest>(p => p.Matches(request));
		}
	}

	extension(DeleteCurrentUserApiRequest request)
	{
		public DeleteUserCommandRequest IsDeleteUserCommandRequest()
		{
			return Matcher.Is<DeleteUserCommandRequest>(p => p.Matches(request));
		}
	}
}

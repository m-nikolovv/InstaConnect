using InstaConnect.Identity.Domain.Features.Common.Helpers;
using InstaConnect.Identity.Domain.Features.Users.Models.Responses;
using InstaConnect.Identity.Events.Features.EmailConfirmationTokens;

namespace InstaConnect.Identity.Application.Tests.Features.Users.Assertions;

public static class UserMatchAssertions
{
	extension(AddUserCommandResponse response)
	{
		public void ShouldSatisfy(AddUserCommandRequest request, User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}
	}

	extension(UpdateUserCommandResponse response)
	{
		public void ShouldSatisfy(UpdateUserCommandRequest request, User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}
	}

	extension(GetUserByIdQueryResponse response)
	{
		public void ShouldSatisfy(GetUserByIdQueryRequest request, User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}
	}

	extension(GetUserDetailsByIdQueryResponse response)
	{
		public void ShouldSatisfy(GetUserDetailsByIdQueryRequest request, User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}
	}

	extension(GetAllUsersQueryResponse response)
	{
		public void ShouldSatisfy(
		GetAllUsersQueryRequest request,
		ICollection<User> users)
		{
			response.ShouldSatisfy(p => p.Matches(request, users));
		}

		public void ShouldSatisfy(
			GetAllUsersQueryRequest request,
			ICollection<User> users,
			ISortEnumTermTransformer<User> termTransformer)
		{
			response.ShouldSatisfy(p => p.Matches(request, users, termTransformer));
		}
	}

	extension(User user)
	{
		public void ShouldSatisfy(AddUserCommandRequest request, IPasswordHasher passwordHasher)
		{
			user.ShouldSatisfy(p => p.Matches(request, passwordHasher));
		}

		public void ShouldSatisfy(UpdateUserCommandRequest request)
		{
			user.ShouldSatisfy(p => p.Matches(request));
		}
	}

	extension(ICollection<EmailConfirmationToken> emailConfirmationTokens)
	{
		public void ShouldSatisfy(AddUserCommandRequest request)
		{
			emailConfirmationTokens.ShouldSatisfy(p => p.Matches(request));
		}

		public void ShouldSatisfy(UpdateUserCommandRequest request)
		{
			emailConfirmationTokens.ShouldSatisfy(p => p.Matches(request));
		}
	}

	extension(UserAddedEventRequest r)
	{
		public void ShouldSatisfy(AddUserCommandRequest request, User entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserUpdatedEventRequest r)
	{
		public void ShouldSatisfy(UpdateUserCommandRequest request, User entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserDeletedEventRequest r)
	{
		public void ShouldSatisfy(DeleteUserCommandRequest request, User entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(ICollection<EmailConfirmationTokenAddedEventRequest> r)
	{
		public void ShouldSatisfy(AddUserCommandRequest request, ICollection<EmailConfirmationToken> entities)
		{
			r.ShouldSatisfy(r => r.Matches(request, entities));
		}
	}

	extension(ICollection<EmailConfirmationTokenDeletedEventRequest> r)
	{
		public void ShouldSatisfy(UpdateUserCommandRequest request, ICollection<EmailConfirmationToken> entities)
		{
			r.ShouldSatisfy(r => r.Matches(request, entities));
		}
	}

	extension(UserResponse? response)
	{
		public void ShouldSatisfy(
		GetUserByIdQueryRequest request,
		User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}

		public void ShouldSatisfy(
		GetUserDetailsByIdQueryRequest request,
		User user)
		{
			response.ShouldSatisfy(p => p.Matches(request, user));
		}
	}

	extension(UserUpdatedNotificationRequest r)
	{
		public void ShouldSatisfy(UpdateUserCommandRequest request, User entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}

	extension(UserDeletedNotificationRequest r)
	{
		public void ShouldSatisfy(DeleteUserCommandRequest request, User entity)
		{
			r.ShouldSatisfy(r => r.Matches(request, entity));
		}
	}
}

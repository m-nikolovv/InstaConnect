using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;
using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;
using InstaConnect.Identity.Domain.Features.Users.Models.Requests;
using InstaConnect.Identity.Events.Features.UserRoles;
using InstaConnect.Identity.Presentation.Features.Users.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

using MongoDB.Driver;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

public static class UserRoleEquals
{
	extension(UserRoleAddedEventRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleDeletedEventRequest r)
	{
		public bool Matches(DeleteUserRoleApiRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleEventRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Body.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleApiRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(UserEventRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, User? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   r.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   r.FirstName == entity.FirstName &&
				   r.LastName == entity.LastName &&
				   r.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   r.CreatedAtUtc == entity.CreatedAtUtc &&
				   r.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeleteUserRoleApiRequest request, User? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   r.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   r.FirstName == entity.FirstName &&
				   r.LastName == entity.LastName &&
				   r.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   r.CreatedAtUtc == entity.CreatedAtUtc &&
				   r.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}

	extension(GetAllUserRolesQueryRequest query)
	{
		public bool Matches(GetAllUserRolesApiRequest request)
		{
			return query.MatchesFilter(request) &&
				   query.MatchesSortable<GetAllUserRolesQueryRequest, UserRolesSortTerm, GetAllUserRolesApiRequest>(request) &&
				   query.MatchesPaginatable(request) &&
				   query.MatchesCurrentUserable(request);
		}

		public bool MatchesFilter(GetAllUserRolesApiRequest request)
		{
			return query.Id == request.Id;
		}
	}

	extension(AddUserRoleCommandRequest command)
	{
		public bool Matches(AddUserRoleApiRequest request)
		{
			return command.Id == request.Id &&
				   command.Role == request.Body.Role;
		}
	}

	extension(DeleteUserRoleCommandRequest command)
	{
		public bool Matches(DeleteUserRoleApiRequest request)
		{
			return command.Id == request.Id &&
				   command.Role == request.Role;
		}
	}

	extension(AddUserRoleApiResponse response)
	{
		public bool Matches(AddUserRoleApiRequest request, UserRole userRole)
		{
			return response.Response.Matches(userRole.Id);
		}
	}

	extension(GetAllUserRolesApiResponse response)
	{
		public bool Matches(
			GetAllUserRolesApiRequest request,
			User user,
			ICollection<UserRole> userRoles)
		{
			return response.Response.MatchesFull(
					   request,
					   (response, userRole) => response.MatchesWithoutUser(userRole),
					   userRole => userRole.MatchesFilter(request),
					   user,
					   userRoles);
		}

		public bool Matches(
			GetAllUserRolesApiRequest request,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
		{
			return response.Response.MatchesFull(
					   request,
					   (response, userRole) => response.MatchesWithoutUser(userRole),
					   userRole => userRole.MatchesFilter(request),
					   user,
					   userRoles,
					   termTransformer);
		}
	}

	extension(UserRole userRole)
	{
		public bool Matches(AddUserRoleApiRequest request)
		{
			return userRole.Id.Matches(request.Id, request.Body.Role) &&
				   userRole.CreatedAtUtc != default;
		}

		public bool MatchesFilter(GetAllUserRolesApiRequest request)
		{
			return userRole.Id.Id.Matches(request.Id);
		}
	}

	extension(UserRoleIdApiResponse response)
	{
		public bool Matches(UserRoleId id)
		{
			return id.Matches(response.Id, response.Role);
		}
	}

	extension(UserRoleApiResponse? response)
	{
		public bool MatchesFull(UserRole? userRole)
		{
			return response != null &&
				   userRole != null &&
				   userRole.Id.Matches(response.Id, response.Role) &&
				   response.User.MatchesFull(userRole.User) &&
				   userRole.CreatedAtUtc == response.CreatedAtUtc;
		}

		public bool MatchesWithoutUser(UserRole? userRole)
		{
			return response != null &&
				   userRole != null &&
				   userRole.Id.Matches(response.Id, response.Role) &&
				   response.User == null &&
				   userRole.CreatedAtUtc == response.CreatedAtUtc;
		}
	}

	extension(UserRoleCollectionApiResponse response)
	{
		public bool MatchesFull<TRequest>(
		TRequest request,
		Func<UserRoleApiResponse, UserRole, bool> matches,
		Func<UserRole, bool> matchesFilter,
		User user,
		ICollection<UserRole> userRoles)
		where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			return response.MatchesCollectionResponse(request, userRoles.Count(matchesFilter)) &&
				   response.User.MatchesFull(user) &&
				   response.UserRoles.MatchesCollectionAndNotEmpty(
													request,
													userRoles,
													response => new(new(response.Id), response.Role),
													userRole => userRole.Id,
													matches,
													matchesFilter);
		}

		public bool MatchesFull<TRequest>(
			TRequest request,
			Func<UserRoleApiResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
			where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			return response.MatchesCollectionResponse(request, userRoles.Count(matchesFilter)) &&
				   response.User.MatchesFull(user) &&
				   response.UserRoles.MatchesSortedCollection(
														  request,
														  userRoles,
														  matches,
														  termTransformer,
														  matchesFilter);
		}

		public bool MatchesWithoutUser<TRequest>(
		TRequest request,
		Func<UserRoleApiResponse, UserRole, bool> matches,
		Func<UserRole, bool> matchesFilter,
		ICollection<UserRole> userRoles)
		where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			return response.MatchesCollectionResponse(request, userRoles.Count(matchesFilter)) &&
				   response.User == null &&
				   response.UserRoles.MatchesCollectionAndNotEmpty(
													request,
													userRoles,
													response => new(new(response.Id), response.Role),
													userRole => userRole.Id,
													matches,
													matchesFilter);
		}

		public bool MatchesWithoutUser<TRequest>(
			TRequest request,
			Func<UserRoleApiResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
			where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			return response.MatchesCollectionResponse(request, userRoles.Count(matchesFilter)) &&
				   response.User == null &&
				   response.UserRoles.MatchesSortedCollection(
														  request,
														  userRoles,
														  matches,
														  termTransformer,
														  matchesFilter);
		}
	}

	extension(UserRoleAddedNotificationRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleDeletedNotificationRequest r)
	{
		public bool Matches(DeleteUserRoleApiRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleNotificationRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Body.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleApiRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}
	}

	extension(UserNotificationRequest r)
	{
		public bool Matches(AddUserRoleApiRequest request, User? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   r.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   r.FirstName == entity.FirstName &&
				   r.LastName == entity.LastName &&
				   r.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   r.CreatedAtUtc == entity.CreatedAtUtc &&
				   r.UpdatedAtUtc == entity.UpdatedAtUtc;
		}

		public bool Matches(DeleteUserRoleApiRequest request, User? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Name.EqualsOrdinalIgnoreCase(entity.Name.Value) &&
				   r.Email.EqualsOrdinalIgnoreCase(entity.Email.Value) &&
				   r.FirstName == entity.FirstName &&
				   r.LastName == entity.LastName &&
				   r.ProfileImageUrl == entity.ProfileImageUrl?.Value &&
				   r.CreatedAtUtc == entity.CreatedAtUtc &&
				   r.UpdatedAtUtc == entity.UpdatedAtUtc;
		}
	}
}

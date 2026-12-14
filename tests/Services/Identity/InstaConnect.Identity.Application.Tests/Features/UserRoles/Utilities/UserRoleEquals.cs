using InstaConnect.Identity.Application.Features.UserRoles.Models;
using InstaConnect.Identity.Application.Features.Users.Abstractions;
using InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;
using InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;
using InstaConnect.Identity.Events.Features.UserRoles;

namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleEquals
{
	extension(UserRoleAddedEventRequest r)
	{
		public bool Matches(AddUserRoleCommandRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleDeletedEventRequest r)
	{
		public bool Matches(DeleteUserRoleCommandRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleEventRequest r)
	{
		public bool Matches(AddUserRoleCommandRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommandRequest request, UserRole? entity)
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
		public bool Matches(AddUserRoleCommandRequest request, User? entity)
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

		public bool Matches(DeleteUserRoleCommandRequest request, User? entity)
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

	extension(GetAllUserRolesQuery query)
	{
		public bool Matches(GetAllUserRolesQueryRequest request)
		{
			return query.MatchesFilter(request) &&
				   query.MatchesSortable<GetAllUserRolesQuery, UserRolesSortTerm, UserRolesSortingQuery, GetAllUserRolesQueryRequest>(request) &&
				   query.MatchesPaginatable<GetAllUserRolesQuery, UserRolesPaginationQuery, GetAllUserRolesQueryRequest>(request) &&
				   query.MatchesCurrentUserable(request);
		}

		public bool MatchesFilter(GetAllUserRolesQueryRequest request)
		{
			return query.Filter.Id.Matches(request.Id);
		}
	}

	extension(AddUserRoleCommand command)
	{
		public bool Matches(AddUserRoleCommandRequest request)
		{
			return command.Id.Matches(request.Id) &&
				   command.Role == request.Role;
		}
	}

	extension(DeleteUserRoleCommand command)
	{
		public bool Matches(DeleteUserRoleCommandRequest request)
		{
			return command.Id.Matches(request.Id, request.Role);
		}
	}

	extension(AddUserRoleCommandResponse response)
	{
		public bool Matches(AddUserRoleCommandRequest request, UserRole userRole)
		{
			return response.Response.Matches(userRole.Id);
		}
	}

	extension(GetAllUserRolesQueryResponse response)
	{
		public bool Matches(
			GetAllUserRolesQueryRequest request,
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
			GetAllUserRolesQueryRequest request,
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
		public bool Matches(AddUserRoleCommandRequest request)
		{
			return userRole.Id.Matches(request.Id, request.Role) &&
				   userRole.CreatedAtUtc != default;
		}

		public bool MatchesFilter(GetAllUserRolesQueryRequest request)
		{
			return userRole.Id.Id.Matches(request.Id);
		}
	}

	extension(UserRoleIdCommandResponse response)
	{
		public bool Matches(UserRoleId id)
		{
			return id.Matches(response.Id, response.Role);
		}
	}

	extension(UserRoleQueryResponse? response)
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

	extension(UserRoleCollectionQueryResponse response)
	{
		public bool MatchesFull<TRequest>(
		TRequest request,
		Func<UserRoleQueryResponse, UserRole, bool> matches,
		Func<UserRole, bool> matchesFilter,
		User user,
		ICollection<UserRole> userRoles)
		where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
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
			Func<UserRoleQueryResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			User user,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
			where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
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
		Func<UserRoleQueryResponse, UserRole, bool> matches,
		Func<UserRole, bool> matchesFilter,
		ICollection<UserRole> userRoles)
		where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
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
			Func<UserRoleQueryResponse, UserRole, bool> matches,
			Func<UserRole, bool> matchesFilter,
			ICollection<UserRole> userRoles,
			ISortEnumTermTransformer<UserRole> termTransformer)
			where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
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
		public bool Matches(AddUserRoleCommandRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleDeletedNotificationRequest r)
	{
		public bool Matches(DeleteUserRoleCommandRequest request, UserRole entity)
		{
			return r.UserRole.Matches(request, entity);
		}
	}

	extension(UserRoleNotificationRequest r)
	{
		public bool Matches(AddUserRoleCommandRequest request, UserRole? entity)
		{
			return entity != null &&
				   r.Id.EqualsOrdinalIgnoreCase(request.Id) &&
				   r.Role == request.Role.GetName() &&
				   r.User.Matches(request, entity.User) &&
				   r.CreatedAtUtc == entity.CreatedAtUtc;
		}

		public bool Matches(DeleteUserRoleCommandRequest request, UserRole? entity)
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
		public bool Matches(AddUserRoleCommandRequest request, User? entity)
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

		public bool Matches(DeleteUserRoleCommandRequest request, User? entity)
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

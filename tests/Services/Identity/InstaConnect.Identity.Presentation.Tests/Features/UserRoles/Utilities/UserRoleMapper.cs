using InstaConnect.Common.Infrastructure.Features.Databases.Helpers;
using InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;
using InstaConnect.Identity.Application.Features.UserRoles.Models;
using InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;
using InstaConnect.Identity.Presentation.Features.Users.Abstractions;

namespace InstaConnect.Identity.Presentation.Tests.Features.UserRoles.Utilities;

public static class UserRoleMapper
{
	extension(UserRole userRole)
	{
		internal UserRoleIdCommandResponse ToIdCommandResponse(
)
		{
			return new(userRole.Id.Id.Id, userRole.Id.Role);
		}

		internal UserRoleQueryResponse ToFullQueryResponse()
		{
			return new(userRole.Id.Id.Id,
					   userRole.Id.Role,
					   userRole.User?.ToFullQueryResponse(),
					   userRole.CreatedAtUtc);
		}

		internal UserRoleQueryResponse ToQueryResponseWithoutUser()
		{
			return new(userRole.Id.Id.Id,
					   userRole.Id.Role,
					   null,
					   userRole.CreatedAtUtc);
		}

		public AddUserRoleCommandResponse ToResponse(
			AddUserRoleApiRequest request)
		{
			return new(userRole.ToIdCommandResponse());
		}
	}

	extension(ICollection<UserRole> userRoles)
	{
		internal UserRoleCollectionQueryResponse ToFullQueryResponse<TRequest>(
			 TRequest request,
			 User user,
			 Func<TRequest, UserRole, bool> filter,
			 Func<TRequest, UserRole, UserRoleQueryResponse> transform)
		where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			var paginator = new Paginator();
			var totalCount = userRoles.Count(userRole => filter(request, userRole));

			return new(user.ToFullQueryResponse(),
					   userRoles.Filter(request, userRole => filter(request, userRole), userRole => transform(request, userRole)),
					   request.Page,
					   request.PageSize,
					   totalCount,
					   paginator.HasNextPage(request.Page, request.PageSize, totalCount),
					   paginator.HasPreviousPage(request.Page));
		}

		internal UserRoleCollectionQueryResponse ToQueryResponseWithoutUser<TRequest>(
			 TRequest request,
			 Func<TRequest, UserRole, bool> filter,
			 Func<TRequest, UserRole, UserRoleQueryResponse> transform)
		where TRequest : ICurrentUserableApiRequest, IPaginatableApiRequest
		{
			var paginator = new Paginator();
			var totalCount = userRoles.Count(userRole => filter(request, userRole));

			return new(null,
					   userRoles.Filter(request, userRole => filter(request, userRole), userRole => transform(request, userRole)),
					   request.Page,
					   request.PageSize,
					   totalCount,
					   paginator.HasNextPage(request.Page, request.PageSize, totalCount),
					   paginator.HasPreviousPage(request.Page));
		}

		public GetAllUserRolesQueryResponse ToResponse(
			GetAllUserRolesApiRequest request,
			User user)
		{
			return new(userRoles.ToFullQueryResponse(
				request,
				user,
				(request, userRole) => userRole.MatchesFilter(request),
				(request, userRole) => userRole.ToQueryResponseWithoutUser()));
		}
	}
}

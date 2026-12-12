namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

internal class UserRoleCollectionResponseFactory : IUserRoleCollectionResponseFactory
{
	private readonly IPaginator _paginator;

	public UserRoleCollectionResponseFactory(IPaginator paginator)
	{
		_paginator = paginator;
	}

	public UserRoleCollectionResponse Create(
		UserResponse? user,
		ICollection<UserRoleResponse> userRoles,
		long totalCount,
		UserRolesPaginationQuery pagination)
	{
		var hasNextPage = _paginator.HasNextPage(pagination.Page, pagination.PageSize, totalCount);
		var hasPreviousPage = _paginator.HasPreviousPage(pagination.Page);

		return new UserRoleCollectionResponse(
			user,
			userRoles,
			pagination.Page,
			pagination.PageSize,
			totalCount,
			hasNextPage,
			hasPreviousPage);
	}
}

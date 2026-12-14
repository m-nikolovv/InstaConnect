namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleResponseFluent : IUserRoleResponseFluent
{
	private readonly IPaginator _paginator;
	private readonly ISortOrdererFactory _sortOrdererFactory;
	private readonly IUserRolesSortTermerFactory _sortTermerFactory;
	private readonly IMongoDbResponseFluentHandler<UserRoleResponse> _fluentHandler;

	public UserRoleResponseFluent(
		IPaginator paginator,
		ISortOrdererFactory sortOrdererFactory,
		IUserRolesSortTermerFactory sortTermerFactory,
		IMongoDbResponseFluentHandler<UserRoleResponse> fluentHandler)
	{
		_paginator = paginator;
		_fluentHandler = fluentHandler;
		_sortTermerFactory = sortTermerFactory;
		_sortOrdererFactory = sortOrdererFactory;
	}

	public IUserRoleResponseFluent Sort(UserRolesSortingQuery query)
	{
		_fluentHandler.Sort(_sortOrdererFactory, _sortTermerFactory, query);

		return this;
	}

	public IUserRoleResponseFluent Paginate(UserRolesPaginationQuery query)
	{
		_fluentHandler.Paginate(_paginator, query);

		return this;
	}

	public async Task<UserRoleResponse?> FirstOrDefaultAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.FirstOrDefaultAsync(cancellationToken);
	}

	public async Task<ICollection<UserRoleResponse>> ToListAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.ToListAsync(cancellationToken);
	}
}

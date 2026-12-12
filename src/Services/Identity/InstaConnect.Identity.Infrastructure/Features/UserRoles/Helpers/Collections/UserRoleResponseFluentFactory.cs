namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleResponseFluentFactory : IUserRoleResponseFluentFactory
{
	private readonly IPaginator _paginator;
	private readonly ISortOrdererFactory _sortOrdererFactory;
	private readonly IUserRolesSortTermerFactory _sortTermerFactory;
	private readonly IMongoDbFluentHandlerFactory _fluentHandlerFactory;

	public UserRoleResponseFluentFactory(
		IPaginator paginator,
		ISortOrdererFactory sortOrdererFactory,
		IUserRolesSortTermerFactory sortTermerFactory,
		IMongoDbFluentHandlerFactory fluentHandlerFactory)
	{
		_paginator = paginator;
		_sortTermerFactory = sortTermerFactory;
		_sortOrdererFactory = sortOrdererFactory;
		_fluentHandlerFactory = fluentHandlerFactory;
	}

	public IUserRoleResponseFluent Create(IAggregateFluent<UserRoleResponse> fluent)
	{
		return new UserRoleResponseFluent(
			_paginator,
			_sortOrdererFactory,
			_sortTermerFactory,
			_fluentHandlerFactory.CreateResponse(fluent));
	}
}

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleFluentFactory : IUserRoleFluentFactory
{
	private readonly IUserRoleIncluderFactory _includerFactory;
	private readonly IMongoDbFluentHandlerFactory _fluentHandlerFactory;
	private readonly IUserRoleResponseFluentFactory _responseFluentFactory;

	public UserRoleFluentFactory(
		IUserRoleIncluderFactory includerFactory,
		IMongoDbFluentHandlerFactory fluentHandlerFactory,
		IUserRoleResponseFluentFactory responseFluentFactory)
	{
		_includerFactory = includerFactory;
		_fluentHandlerFactory = fluentHandlerFactory;
		_responseFluentFactory = responseFluentFactory;
	}

	public IUserRoleFluent Create(IAggregateFluent<UserRole> fluent)
	{
		return new UserRoleFluent(
			_includerFactory,
			_responseFluentFactory,
			_fluentHandlerFactory.Create<UserRole, UserRoleId>(fluent));
	}
}

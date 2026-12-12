using InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleCollection : IUserRoleCollection
{
	private readonly IUserRoleFluentFactory _fluentFactory;
	private readonly IMongoDbCollectionHandler<UserRole, UserRoleId> _collectionHandler;

	public UserRoleCollection(
		IUserRoleFluentFactory fluentFactory,
		IMongoDbCollectionHandler<UserRole, UserRoleId> collectionHandler)
	{
		_fluentFactory = fluentFactory;
		_collectionHandler = collectionHandler;
	}

	public IUserRoleFluent AggregateFluent()
	{
		var fluent = _collectionHandler.AggregateWithIgnoreCaseCollation();

		return _fluentFactory.Create(fluent);
	}

	public async Task AddAsync(
		UserRole entity,
		CancellationToken cancellationToken)
	{
		await _collectionHandler.InsertAsync(entity, cancellationToken);
	}

	public async Task AddRangeAsync(
		IEnumerable<UserRole> entities,
		CancellationToken cancellationToken)
	{
		await _collectionHandler.InsertRangeAsync(entities, cancellationToken);
	}

	public async Task DeleteAsync(
		UserRole entity,
		CancellationToken cancellationToken)
	{
		await _collectionHandler.RemoveAsync(entity.Id.GetFilter(), cancellationToken);
	}

	public async Task DeleteByParentAsync(
		FilterDefinition<UserRole> filter,
		CancellationToken cancellationToken)
	{
		await _collectionHandler.RemoveRangeAsync(filter, cancellationToken);
	}
}

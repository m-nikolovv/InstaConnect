namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Includers;

internal class UserIncluder : IUserRoleIncluder
{
	private readonly IMongoCollection<User> _collection;

	public UserIncluder(IMongoCollection<User> collection)
	{
		_collection = collection;
	}

	public IdentityDestinationType DestinationType => IdentityDestinationType.UserRole;

	public IdentityIncludeType IncludeType => IdentityIncludeType.User;

	public IAggregateFluent<UserRole> Include(IAggregateFluent<UserRole> aggregate)
	{
		return aggregate
			.IncludeOne(
				_collection,
				p => p.Id.Id,
				l => l.Id,
				p => p.User!
			);
	}
}

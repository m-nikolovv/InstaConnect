namespace InstaConnect.Identity.Infrastructure.Features.Users.Helpers.Includers;

internal class UserRolesIncluder : IUserIncluder
{
	private readonly IMongoCollection<UserRole> _collection;

	public UserRolesIncluder(IMongoCollection<UserRole> collection)
	{
		_collection = collection;
	}

	public IdentityDestinationType DestinationType => IdentityDestinationType.User;

	public IdentityIncludeType IncludeType => IdentityIncludeType.UserRole;

	public IAggregateFluent<User> Include(IAggregateFluent<User> aggregate)
	{
		return aggregate
			.IncludeMany(
				_collection,
				p => p.Id,
				l => l.Id.Id,
				p => p.UserRoles
			);
	}
}

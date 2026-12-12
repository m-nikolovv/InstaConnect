namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleCollectionInitializer : MongoDbCollectionInitializer<UserRole>
{
	public UserRoleCollectionInitializer(IMongoCollection<UserRole> collection)
		: base(
			collection,
			[
				Builders<UserRole>.IndexKeys.Ascending(c => c.Id.Id.Id).Ascending(c => c.CreatedAtUtc).ToIndex(),
				Builders<UserRole>.IndexKeys.Ascending(c => c.Id.Id).ToIndex()
			])
	{
	}
}

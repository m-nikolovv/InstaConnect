namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Entities;

public class UserRole : IEntityWithId<UserRoleId>
{
	public UserRole()
	{
		Id = new(new(string.Empty), Role.None);
	}

	public UserRole(UserRoleId id, DateTimeOffset createdAtUtc)
	{
		Id = id;
		CreatedAtUtc = createdAtUtc;
	}

	public UserRoleId Id { get; }

	public DateTimeOffset CreatedAtUtc { get; }

	public User? User { get; private set; }

	public UserRole AddUser(User? user)
	{
		User = user;

		return this;
	}
}

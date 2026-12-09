namespace InstaConnect.Posts.Domain.Features.Users.Models.ValueObjects;

public record UserId(string Id) : IEntityId
{
	public bool Is(UserId id)
	{
		return Id.EqualsOrdinalIgnoreCase(id.Id);
	}

	public bool IsEmpty()
	{
		return Id.IsNullOrEmptyOrWhiteSpace();
	}
}

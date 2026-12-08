using InstaConnect.Posts.Domain.Features.Users.Models.Entities;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;

public class ClaimsBuilderFactory
{
	public ClaimsBuilder Create(User user)
	{
		return new(user);
	}
}

namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Builders;

public class UpdateUserApiRequestBuilderFactory
{
	public UpdateUserApiRequestBuilder Create(User user)
	{
		return new(user);
	}
}

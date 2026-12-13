using InstaConnect.Follows.Domain.Features.Users.Helpers;
using InstaConnect.Follows.Domain.Tests.Features.Users.Assertions;
using InstaConnect.Follows.Domain.Tests.Unit.Features.Users.Utilities;
using InstaConnect.Follows.Tests.Features.Users.Assertions;

namespace InstaConnect.Follows.Domain.Tests.Unit.Features.Users.Factories;

public class CreateUserFactoryUnitTests : BaseUserDomainCommandUnitTest
{
	private readonly UserFactory _factory;

	public CreateUserFactoryUnitTests()
	{
		_factory = new();
	}

	[Fact]
	public void Create_ShouldCreateUser_WhenRequestIsValid()
	{
		// Act
		var response = _factory.Create(
			FollowerId,
			Follower.FirstName,
			Follower.LastName,
			Follower.Name,
			Follower.Email,
			Follower.ProfileImageUrl,
			Follower.CreatedAtUtc,
			Follower.UpdatedAtUtc);

		// Assert
		response.ShouldSatisfy(Follower);
	}
}

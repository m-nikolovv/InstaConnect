using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;
using InstaConnect.Follows.Tests.Features.Follows.Builders;
using InstaConnect.Follows.Tests.Features.Users.Builders;

namespace InstaConnect.Follows.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseTest
{
	protected UserBuilderFactory UserBuilderFactory { get; }
	protected UserBuilder UserBuilder { get; }
	protected User User { get; }
	protected ICollection<User> Users { get; }

	protected UserIdBuilderFactory UserIdBuilderFactory { get; }
	protected UserIdBuilder UserIdBuilder { get; }
	protected UserId UserId { get; }

	protected UserBuilderFactory FollowerBuilderFactory { get; }
	protected UserBuilder FollowerBuilder { get; }
	protected User Follower { get; }
	protected ICollection<User> Followers { get; }

	protected UserBuilderFactory FollowingBuilderFactory { get; }
	protected UserBuilder FollowingBuilder { get; }
	protected User Following { get; }
	protected ICollection<User> Followings { get; }

	protected FollowBuilderFactory FollowBuilderFactory { get; }
	protected FollowBuilder FollowBuilder { get; }
	protected Follow Follow { get; }
	protected ICollection<Follow> Follows { get; }

	protected ICollection<Follow> UserFollowFollowers { get; }
	protected FollowIdRangeBuilderFactory UserFollowFollowerIdRangeBuilderFactory { get; }
	protected FollowIdRangeBuilder UserFollowFollowerIdRangeBuilder { get; }
	protected ICollection<FollowId> UserFollowFollowerIds { get; }
	protected ICollection<FollowResponse> UserFollowFollowerResponses { get; }

	protected ICollection<Follow> UserFollowFollowings { get; }
	protected FollowIdRangeBuilderFactory UserFollowFollowingIdRangeBuilderFactory { get; }
	protected FollowIdRangeBuilder UserFollowFollowingIdRangeBuilder { get; }
	protected ICollection<FollowId> UserFollowFollowingIds { get; }
	protected ICollection<FollowResponse> UserFollowFollowingResponses { get; }

	protected BaseUserTest()
	{
		UserBuilderFactory = new();
		UserBuilder = UserBuilderFactory.Create();
		User = UserBuilder.Build();
		Users = User.Generate();

		UserIdBuilderFactory = new();
		UserIdBuilder = UserIdBuilderFactory.Create(User.Id);
		UserId = UserIdBuilder.Build();

		FollowerBuilderFactory = new();
		FollowerBuilder = FollowerBuilderFactory.Create();
		Follower = FollowerBuilder.Build();
		Followers = Follower.Generate();

		FollowingBuilderFactory = new();
		FollowingBuilder = FollowingBuilderFactory.Create();
		Following = FollowingBuilder.Build();
		Followings = Following.Generate();

		FollowBuilderFactory = new();
		FollowBuilder = FollowBuilderFactory.Create(Follower, Following);
		Follow = FollowBuilder.BuildAttached();
		Follows = Follow.GenerateAttached(Followers, Followings);

		UserFollowFollowers = [.. User.FollowFollowers];
		UserFollowFollowerIdRangeBuilderFactory = new();
		UserFollowFollowerIdRangeBuilder = UserFollowFollowerIdRangeBuilderFactory.Create(UserFollowFollowers.Ids);
		UserFollowFollowerIds = UserFollowFollowerIdRangeBuilder.Build();
		UserFollowFollowerResponses = UserFollowFollowers.ToFullResponse(UserId);

		UserFollowFollowings = [.. User.FollowFollowings];
		UserFollowFollowingIdRangeBuilderFactory = new();
		UserFollowFollowingIdRangeBuilder = UserFollowFollowingIdRangeBuilderFactory.Create(UserFollowFollowings.Ids);
		UserFollowFollowingIds = UserFollowFollowingIdRangeBuilder.Build();
		UserFollowFollowingResponses = UserFollowFollowings.ToFullResponse(UserId);
	}
}

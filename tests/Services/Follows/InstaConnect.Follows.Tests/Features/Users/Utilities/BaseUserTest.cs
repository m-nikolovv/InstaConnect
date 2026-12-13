using InstaConnect.Follows.Domain.Features.Follows.Models.Responses;
using InstaConnect.Follows.Tests.Features.Follows.Builders;
using InstaConnect.Follows.Tests.Features.Users.Builders;

namespace InstaConnect.Follows.Tests.Features.Users.Utilities;

public abstract class BaseUserTest : BaseTest
{
	protected UserBuilderFactory FollowerBuilderFactory { get; }
	protected UserBuilder FollowerBuilder { get; }
	protected User Follower { get; }
	protected ICollection<User> Followers { get; }

	protected UserIdBuilderFactory FollowerIdBuilderFactory { get; }
	protected UserIdBuilder FollowerIdBuilder { get; }
	protected UserId FollowerId { get; }

	protected UserBuilderFactory FollowingBuilderFactory { get; }
	protected UserBuilder FollowingBuilder { get; }
	protected User Following { get; }
	protected ICollection<User> Followings { get; }

	protected FollowBuilderFactory FollowBuilderFactory { get; }
	protected FollowBuilder FollowBuilder { get; }
	protected Follow Follow { get; }
	protected ICollection<Follow> Follows { get; }

	protected ICollection<Follow> FollowerFollowFollowers { get; }
	protected FollowIdRangeBuilderFactory FollowerFollowFollowerIdRangeBuilderFactory { get; }
	protected FollowIdRangeBuilder FollowerFollowFollowerIdRangeBuilder { get; }
	protected ICollection<FollowId> FollowerFollowFollowerIds { get; }
	protected ICollection<FollowResponse> FollowerFollowFollowerResponses { get; }

	protected ICollection<Follow> FollowerFollowFollowings { get; }
	protected FollowIdRangeBuilderFactory FollowerFollowFollowingIdRangeBuilderFactory { get; }
	protected FollowIdRangeBuilder FollowerFollowFollowingIdRangeBuilder { get; }
	protected ICollection<FollowId> FollowerFollowFollowingIds { get; }
	protected ICollection<FollowResponse> FollowerFollowFollowingResponses { get; }

	protected BaseUserTest()
	{
		FollowerBuilderFactory = new();
		FollowerBuilder = FollowerBuilderFactory.Create();
		Follower = FollowerBuilder.Build();
		Followers = Follower.Generate();

		FollowerIdBuilderFactory = new();
		FollowerIdBuilder = FollowerIdBuilderFactory.Create(Follower.Id);
		FollowerId = FollowerIdBuilder.Build();

		FollowingBuilderFactory = new();
		FollowingBuilder = FollowingBuilderFactory.Create();
		Following = FollowingBuilder.Build();
		Followings = Following.Generate();

		FollowBuilderFactory = new();
		FollowBuilder = FollowBuilderFactory.Create(Follower, Following);
		Follow = FollowBuilder.BuildAttached();
		Follows = Follow.GenerateAttached(Followers, Followings);

		FollowerFollowFollowers = [.. Follower.FollowFollowers];
		FollowerFollowFollowerIdRangeBuilderFactory = new();
		FollowerFollowFollowerIdRangeBuilder = FollowerFollowFollowerIdRangeBuilderFactory.Create(FollowerFollowFollowers.Ids);
		FollowerFollowFollowerIds = FollowerFollowFollowerIdRangeBuilder.Build();
		FollowerFollowFollowerResponses = FollowerFollowFollowers.ToFullResponse(FollowerId);

		FollowerFollowFollowings = [.. Follower.FollowFollowings];
		FollowerFollowFollowingIdRangeBuilderFactory = new();
		FollowerFollowFollowingIdRangeBuilder = FollowerFollowFollowingIdRangeBuilderFactory.Create(FollowerFollowFollowings.Ids);
		FollowerFollowFollowingIds = FollowerFollowFollowingIdRangeBuilder.Build();
		FollowerFollowFollowingResponses = FollowerFollowFollowings.ToFullResponse(FollowerId);
	}
}

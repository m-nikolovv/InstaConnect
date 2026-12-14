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

	protected UserIdRangeBuilderFactory FollowerIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder FollowerIdRangeBuilder { get; }
	protected ICollection<UserId> FollowerIds { get; }

	protected UserBuilderFactory FollowingBuilderFactory { get; }
	protected UserBuilder FollowingBuilder { get; }
	protected User Following { get; }
	protected ICollection<User> Followings { get; }

	protected UserIdBuilderFactory FollowingIdBuilderFactory { get; }
	protected UserIdBuilder FollowingIdBuilder { get; }
	protected UserId FollowingId { get; }

	protected UserIdRangeBuilderFactory FollowingIdRangeBuilderFactory { get; }
	protected UserIdRangeBuilder FollowingIdRangeBuilder { get; }
	protected ICollection<UserId> FollowingIds { get; }

	protected FollowBuilderFactory FollowBuilderFactory { get; }
	protected FollowBuilder FollowBuilder { get; }
	protected Follow Follow { get; }
	protected ICollection<Follow> Follows { get; }

	protected FollowIdBuilderFactory FollowIdBuilderFactory { get; }
	protected FollowIdBuilder FollowIdBuilder { get; }
	protected FollowId FollowId { get; }

	protected FollowIdRangeBuilderFactory FollowIdRangeBuilderFactory { get; }
	protected FollowIdRangeBuilder FollowIdRangeBuilder { get; }
	protected ICollection<FollowId> FollowIds { get; }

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

		FollowerIdRangeBuilderFactory = new();
		FollowerIdRangeBuilder = FollowerIdRangeBuilderFactory.Create(Followers.Ids);
		FollowerIds = FollowerIdRangeBuilder.Build();

		FollowingBuilderFactory = new();
		FollowingBuilder = FollowingBuilderFactory.Create();
		Following = FollowingBuilder.Build();
		Followings = Following.Generate();

		FollowingIdBuilderFactory = new();
		FollowingIdBuilder = FollowingIdBuilderFactory.Create(Following.Id);
		FollowingId = FollowingIdBuilder.Build();

		FollowingIdRangeBuilderFactory = new();
		FollowingIdRangeBuilder = FollowingIdRangeBuilderFactory.Create(Followings.Ids);
		FollowingIds = FollowingIdRangeBuilder.Build();

		FollowBuilderFactory = new();
		FollowBuilder = FollowBuilderFactory.Create(Follower, Following);
		Follow = FollowBuilder.BuildAttached();
		Follows = Follow.GenerateAttached(Followers, Followings);

		FollowIdBuilderFactory = new();
		FollowIdBuilder = FollowIdBuilderFactory.Create(Follow.Id);
		FollowId = FollowIdBuilder.Build();

		FollowIdRangeBuilderFactory = new();
		FollowIdRangeBuilder = FollowIdRangeBuilderFactory.Create(Follows.Ids);
		FollowIds = FollowIdRangeBuilder.Build();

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

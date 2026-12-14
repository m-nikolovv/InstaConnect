namespace InstaConnect.Follows.Tests.Features.Follows.Utilities;

public static class FollowReference
{
	extension(ICollection<Follow> follows)
	{
		public ICollection<Follow> SetFollower()
		{
			foreach (var follow in follows)
			{
				follow.SetFollower();
			}

			return follows;
		}

		public ICollection<Follow> SetFollowing()
		{
			foreach (var follow in follows)
			{
				follow.SetFollowing();
			}

			return follows;
		}

		public Follow FirstNot(Follow follow)
		{
			return follows.First(f => f.Id != follow.Id);
		}

		public Follow FirstByFollowerAndNotFollowing(User follower, User following)
		{
			return follows.First(f => f.Id.FollowerId == follower.Id && f.Id.FollowingId != following.Id);
		}

		public Follow FirstByFollowingAndNotFollower(User following, User follower)
		{
			return follows.First(f => f.Id.FollowingId == following.Id && f.Id.FollowerId != follower.Id);
		}
	}
	extension(Follow? follow)
	{
		public Follow? SetFollower()
		{
			follow?.Follower?.AddFollowFollowing(follow);

			return follow;
		}

		public Follow? SetFollowing()
		{
			follow?.Following?.AddFollowFollower(follow);

			return follow;
		}
	}
}

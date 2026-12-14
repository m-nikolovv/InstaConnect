namespace InstaConnect.Posts.Tests.Features.PostLikes.Utilities;

public static class PostLikeReference
{
	extension(ICollection<PostLike> postLikes)
	{
		public ICollection<PostLike> SetUser()
		{
			foreach (var postLike in postLikes)
			{
				postLike.SetUser();
			}

			return postLikes;
		}

		public ICollection<PostLike> SetPost()
		{
			foreach (var postLike in postLikes)
			{
				postLike.SetPost();
			}

			return postLikes;
		}

		public PostLike FirstNot(PostLike postLike)
		{
			return postLikes.First(p => p.Id != postLike.Id);
		}

		public PostLike FirstByPostAndNotUser(Post post, User user)
		{
			return postLikes.First(p => p.Id.Id == post.Id && p.Id.UserId != user.Id);
		}

		public PostLike FirstByUserAndNotPost(User user, Post post)
		{
			return postLikes.First(p => p.Id.UserId == user.Id && p.Id.Id != post.Id);
		}
	}

	extension(PostLike? postLike)
	{
		public PostLike? SetUser()
		{
			postLike?.User?.AddPostLike(postLike);

			return postLike;
		}

		public PostLike? SetPost()
		{
			postLike?.Post?.AddPostLike(postLike);
			postLike?.Post?.SetUser();

			return postLike;
		}
	}
}

namespace InstaConnect.Posts.Tests.Features.Posts.Utilities;

public static class PostReference
{
	extension(ICollection<Post> posts)
	{
		public ICollection<Post> SetUser()
		{
			foreach (var post in posts)
			{
				post.SetUser();
			}

			return posts;
		}

		public ICollection<PostLike> PostLikes => [.. posts.SelectMany(p => p.PostLikes)];

		public ICollection<PostImage> PostImages => [.. posts.SelectMany(p => p.PostImages)];

		public ICollection<PostComment> PostComments => [.. posts.SelectMany(p => p.PostComments)];

		public Post FirstNot(Post post)
		{
			return posts.First(p => p.Id != post.Id);
		}

		public Post FirstByNotUser(User user)
		{
			return posts.First(p => p.UserId != user.Id);
		}
	}

	extension(Post? post)
	{
		public Post? SetUser()
		{
			post?.User?.AddPost(post);

			return post;
		}
	}
}
